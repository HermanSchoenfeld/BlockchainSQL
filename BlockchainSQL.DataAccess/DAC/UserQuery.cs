// Copyright (c) Herman Schoenfeld 2018 - Present. All rights reserved. (https://sphere10.com/products/blockchainsql)
// Author: Herman Schoenfeld <herman@sphere10.com>
//
// Distributed under the GPLv3 software license, see the accompanying file LICENSE
// or visit https://github.com/HermanSchoenfeld/blockchainsql/blob/master/LICENSE
//
// This notice must not be removed when duplicating this file or its contents, in whole or in part.

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SqlServer.Management.SqlParser.Parser;
using Microsoft.SqlServer.Management.SqlParser.SqlCodeDom;
using Sphere10.Framework;

namespace BlockchainSQL.DataAccess {

	/// <summary>
	/// A query that a visitor of the web explorer typed, checked to be exactly one SELECT statement. It is the only form in which a
	/// visitor's text reaches <see cref="ApplicationDAC.ExecuteUserSQL"/>, which pastes it into a paging statement of its own.
	/// </summary>
	/// <remarks>
	/// Until version 1.2 the text was pasted as it was typed, and the only check was for <c>@@</c>. A text such as
	/// <c>SELECT 1) SELECT 2; DROP TABLE X --</c> closed the paging statement and ran statements of its own. The final ORDER BY was
	/// moved into the paging statement by putting it into a comment, which a <c>*/</c> inside the ORDER BY ended early.
	/// The check reads the text with Microsoft's SQL Server parser. It limits what the text is, not what a SELECT may read, so the
	/// account of the web explorer's blockchain connection should be allowed to read that database and nothing else.
	/// </remarks>
	public sealed class UserQuery {

		// The shape of the paging statement that the two parts are pasted into, each ending its own line
		private const string PastedShape = "WITH Q AS (\n{0}\n), P AS (\nSELECT *, ROW_NUMBER() OVER ({1}\n) AS R FROM Q\n)\nSELECT * FROM P WHERE R > 0";

		private UserQuery(string selectSql, string orderByClause) {
			SelectSql = selectSql;
			OrderByClause = orderByClause;
		}

		/// <summary>The SELECT statement without its final ORDER BY clause.</summary>
		public string SelectSql { get; }

		/// <summary>The final ORDER BY clause of the statement, which orders the pages, or null when it has none.</summary>
		public string OrderByClause { get; }

		/// <summary>Checks a visitor's text and splits it into the statement and its final ORDER BY clause.</summary>
		/// <returns>The query, or the reason why the text is refused.</returns>
		public static Result<UserQuery> Parse(string sql) {
			var result = Result<UserQuery>.Default;

			// An empty text is no query
			if (string.IsNullOrWhiteSpace(sql)) {
				result.AddError("Enter a query.");
				return result;
			}

			// Server variables stay refused, as before
			if (sql.Contains("@@")) {
				result.AddError("Queries cannot refer to database environment variables");
				return result;
			}

			// A text that leaves the paging statement is not a statement by itself, so the parser reports it
			var parsed = Parser.Parse(sql);
			var errors = parsed.Errors.Where(error => !error.IsWarning).ToArray();
			if (errors.Length > 0) {
				result.AddError("The query is not valid SQL: {0}", errors[0].Message);
				return result;
			}

			// Exactly one statement, and it reads
			var statements = parsed.Script.Batches.SelectMany(batch => batch.Statements).ToArray();
			if (statements.Length != 1 || statements[0] is not SqlSelectStatement select) {
				result.AddError("Only a single SELECT statement can be run.");
				return result;
			}

			// The statement becomes a common table expression, which can neither define its own nor create a table
			if (select.QueryWithClause != null) {
				result.AddError("A query cannot start with WITH.");
				return result;
			}
			if (Descendants(select).OfType<SqlSelectIntoClause>().Any()) {
				result.AddError("A query cannot use SELECT INTO.");
				return result;
			}

			// The final ORDER BY is cut out by its position, because a common table expression cannot have one. It orders the pages instead.
			var orderBy = select.SelectSpecification.OrderByClause;
			var statementStart = select.StartLocation.Offset;
			string selectSql, orderByClause;
			if (orderBy == null) {
				selectSql = WithoutTerminator(sql.Substring(statementStart, select.Length));
				orderByClause = null;
			} else {
				var orderByStart = orderBy.StartLocation.Offset;
				var orderByEnd = orderByStart + orderBy.Length;
				var statementEnd = statementStart + select.Length;
				selectSql = WithoutTerminator(sql.Substring(statementStart, orderByStart - statementStart) + sql.Substring(orderByEnd, statementEnd - orderByEnd));
				orderByClause = WithoutTerminator(sql.Substring(orderByStart, orderBy.Length));
			}

			// The two parts are checked once more in the shape they are pasted in. A part that swallows or closes the text around it,
			// such as a comment that never ends, leaves that shape broken or with more than one statement.
			var pasted = Parser.Parse(PastedShape.FormatWith(selectSql, orderByClause ?? "ORDER BY (SELECT 1)"));
			var pastedStatements = pasted.Script.Batches.SelectMany(batch => batch.Statements).ToArray();
			if (pasted.Errors.Any(error => !error.IsWarning) || pastedStatements.Length != 1 || pastedStatements[0] is not SqlSelectStatement) {
				result.AddError("Only a single SELECT statement can be run.");
				return result;
			}

			result.Value = new UserQuery(selectSql, orderByClause);
			return result;
		}

		// A statement inside a common table expression has no terminator of its own
		private static string WithoutTerminator(string sql) => sql.TrimEnd().TrimEnd(';').TrimEnd();

		private static IEnumerable<SqlCodeObject> Descendants(SqlCodeObject node)
			=> node.Children.SelectMany(child => new[] { child }.Concat(Descendants(child)));

	}
}
