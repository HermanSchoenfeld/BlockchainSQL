// Copyright (c) Herman Schoenfeld 2018 - Present. All rights reserved. (https://sphere10.com/products/blockchainsql)
// Author: Herman Schoenfeld <herman@sphere10.com>
//
// Distributed under the GPLv3 software license, see the accompanying file LICENSE
// or visit https://github.com/HermanSchoenfeld/blockchainsql/blob/master/LICENSE
//
// This notice must not be removed when duplicating this file or its contents, in whole or in part.

using System.Data;
using System.Linq;
using BlockchainSQL.DataAccess;
using NUnit.Framework;
using Sphere10.Framework.Data;

namespace BlockchainSQL.NUnit {
	/// <summary>
	/// Runs checked visitor queries through the paging statement on the scratch SQL Server database of <see cref="BaseTestFixture"/>.
	/// Like every fixture of that base it runs only when a test server is configured.
	/// </summary>
	[TestFixture]
	[NonParallelizable]
	public class UserQueryExecutionTests : BaseTestFixture {

		[Test]
		public void AQueryIsPagedInItsOwnOrder() {
			// Five rows that the query makes itself, newest first, two to a page
			var dac = BlockchainDatabase.NewDAC(new MSSQLDAC(GetConnectionString(DBMSType.SQLServer)));
			var query = UserQuery.Parse("SELECT N FROM (VALUES (1), (2), (3), (4), (5)) AS T(N) ORDER BY N DESC -- newest first").Value;

			// Each page holds the next two in that order, and the paging column is not shown
			var first = dac.ExecuteUserSQL(query, 0, 2, out _);
			var second = dac.ExecuteUserSQL(query, 1, 2, out _);
			Assert.That(first.Columns.Cast<DataColumn>().Select(column => column.ColumnName), Is.EqualTo(new[] { "N" }));
			Assert.That(first.Rows.Cast<DataRow>().Select(row => (int)row[0]), Is.EqualTo(new[] { 5, 4 }));
			Assert.That(second.Rows.Cast<DataRow>().Select(row => (int)row[0]), Is.EqualTo(new[] { 3, 2 }));
		}

		[Test]
		public void AQueryWithoutAnOrderAndWithATerminatorRuns() {
			var dac = BlockchainDatabase.NewDAC(new MSSQLDAC(GetConnectionString(DBMSType.SQLServer)));
			var table = dac.ExecuteUserSQL(UserQuery.Parse("SELECT ID FROM [Branch]; -- all of them").Value, 0, 10, out _);
			Assert.That(table.Rows.Count, Is.EqualTo(new MSSQLDAC(GetConnectionString(DBMSType.SQLServer)).ExecuteScalar<int>("SELECT COUNT(*) FROM [Branch]")));
		}

		[Test]
		public void ACommentEndInsideTheOrderByRunsNothingElse() {
			// The literal of this ORDER BY ended the comment that version 1.1 put it into, and the rest then ran as statements
			var plain = new MSSQLDAC(GetConnectionString(DBMSType.SQLServer));
			var dac = BlockchainDatabase.NewDAC(plain);
			var query = UserQuery.Parse("SELECT ID FROM [Branch] ORDER BY CASE WHEN CAST(ID AS VARCHAR(20)) = '*/ ) SELECT 1 AS A; DROP TABLE [Text]; --' THEN 0 ELSE 1 END, ID").Value;

			// It is an ordinary query now, and the table it named is still there
			var table = dac.ExecuteUserSQL(query, 0, 10, out _);
			Assert.That(table.Rows.Count, Is.GreaterThan(0));
			Assert.That(plain.GetSchema().Tables.Select(found => found.Name), Does.Contain("Text"));
		}
	}
}
