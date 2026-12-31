// Copyright (c) Herman Schoenfeld 2018 - Present. All rights reserved. (https://sphere10.com/products/blockchainsql)
// Author: Herman Schoenfeld <herman@sphere10.com>
//
// Distributed under the GPLv3 software license, see the accompanying file LICENSE
// or visit https://github.com/HermanSchoenfeld/blockchainsql/blob/master/LICENSE
//
// This notice must not be removed when duplicating this file or its contents, in whole or in part.

using BlockchainSQL.DataAccess;
using NUnit.Framework;
using Sphere10.Framework;

namespace BlockchainSQL.NUnit {
	/// <summary>
	/// Checks that a visitor's query is accepted only as one SELECT statement, and that its final ORDER BY is taken out by position.
	/// The check runs on the text alone, so the tests need no database. <see cref="UserQueryExecutionTests"/> runs checked queries.
	/// </summary>
	[TestFixture]
	public class UserQueryTests {

		[TestCase("SELECT 1 AS One")]
		[TestCase("SELECT TOP 10 * FROM Block WHERE Height > 5")]
		[TestCase("SELECT B.Height, COUNT(*) AS N FROM Block B INNER JOIN [Transaction] T ON T.BlockID = B.ID GROUP BY B.Height")]
		[TestCase("SELECT Height FROM Block UNION ALL SELECT Height FROM Block")]
		[TestCase("-- newest first\nSELECT * FROM Block /* all columns */")]
		public void ASingleSelectIsAccepted(string sql) {
			var query = UserQuery.Parse(sql);
			Assert.That(query.IsSuccess, Is.True, query.ErrorMessages.ToDelimittedString(" "));
			Assert.That(query.Value.OrderByClause, Is.Null);
		}

		// Each of these closed the paging statement of version 1.1, or ran beside it
		[TestCase("SELECT 1 AS One) SELECT 2 AS Two; DROP TABLE Block --")]
		[TestCase("SELECT 1 AS One; DROP TABLE Block")]
		[TestCase("SELECT 1 AS One\nGO\nDROP TABLE Block")]
		[TestCase("SELECT 1 AS One), X AS (SELECT 2 AS Two")]
		[TestCase("DROP TABLE Block")]
		[TestCase("DELETE FROM Block")]
		[TestCase("UPDATE Block SET Height = 0")]
		[TestCase("INSERT INTO Block (Height) VALUES (1)")]
		[TestCase("EXEC sp_who")]
		[TestCase("SELECT * INTO Copy FROM Block")]
		[TestCase("WITH X AS (SELECT 1 AS One) SELECT * FROM X")]
		[TestCase("SELECT @@VERSION AS V")]
		[TestCase("")]
		[TestCase("   ")]
		[TestCase(null)]
		public void AnythingButASingleSelectIsRefused(string sql) {
			var query = UserQuery.Parse(sql);
			Assert.That(query.IsFailure, Is.True, sql);
			Assert.That(query.ErrorMessages, Is.Not.Empty);
		}

		[Test]
		public void TheFinalOrderByIsTakenOutAndKept() {
			var query = UserQuery.Parse("SELECT Height, Hash FROM Block WHERE Height < 10 ORDER BY Height DESC").Value;
			Assert.That(query.SelectSql.Trim(), Is.EqualTo("SELECT Height, Hash FROM Block WHERE Height < 10"));
			Assert.That(query.OrderByClause, Is.EqualTo("ORDER BY Height DESC"));
		}

		[Test]
		public void AnOrderByOfASubqueryStays() {
			var query = UserQuery.Parse("SELECT * FROM (SELECT TOP 5 Height FROM Block ORDER BY Height) T").Value;
			Assert.That(query.SelectSql, Does.Contain("ORDER BY Height"));
			Assert.That(query.OrderByClause, Is.Null);
		}

		[Test]
		public void ACommentEndInsideTheOrderByOpensNothing() {
			// Version 1.1 put the ORDER BY into a comment, which this literal ended, so the text after it ran as statements
			var query = UserQuery.Parse("SELECT Height FROM Block ORDER BY CASE WHEN Hash = '*/ ; DROP TABLE Block; --' THEN 0 ELSE 1 END").Value;
			Assert.That(query.SelectSql.Trim(), Is.EqualTo("SELECT Height FROM Block"));
			Assert.That(query.SelectSql, Does.Not.Contain("/*").And.Not.Contain("DROP"));
			Assert.That(query.OrderByClause, Does.StartWith("ORDER BY CASE").And.EndWith("END"));
		}

		[TestCase("SELECT 1 AS One /* never closed")]
		[TestCase("SELECT Height FROM Block ORDER BY Height /* never closed")]
		[TestCase("SELECT Height /* never closed FROM Block")]
		public void ACommentThatNeverEndsSwallowsNothing(string sql) {
			// The parser reads such a comment up to the end of the text. Whatever is accepted holds no part of it.
			var query = UserQuery.Parse(sql);
			if (query.IsFailure)
				return;
			Assert.That(query.Value.SelectSql, Does.Not.Contain("/*"));
			Assert.That(query.Value.OrderByClause ?? string.Empty, Does.Not.Contain("/*"));
		}

		[Test]
		public void AStatementTerminatorIsDropped() {
			Assert.That(UserQuery.Parse("SELECT 1 AS One;").Value.SelectSql, Is.EqualTo("SELECT 1 AS One"));
			Assert.That(UserQuery.Parse("SELECT Height FROM Block ORDER BY Height;").Value.OrderByClause, Is.EqualTo("ORDER BY Height"));
		}
	}
}
