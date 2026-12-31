// Copyright (c) Herman Schoenfeld 2018 - Present. All rights reserved. (https://sphere10.com/products/blockchainsql)
// Author: Herman Schoenfeld <herman@sphere10.com>
//
// Distributed under the GPLv3 software license, see the accompanying file LICENSE
// or visit https://github.com/HermanSchoenfeld/blockchainsql/blob/master/LICENSE
//
// This notice must not be removed when duplicating this file or its contents, in whole or in part.

using System.Data.SqlClient;
using System.Linq;
using BlockchainSQL.DataAccess;
using BlockchainSQL.DataAccess.NHibernate;
using NUnit.Framework;
using Sphere10.Framework.Data;

namespace BlockchainSQL.NUnit {
	/// <summary>
	/// Checks, on the scratch SQL Server database of <see cref="BaseTestFixture"/>, that completing an existing blockchain database
	/// (Append) keeps its rows and creates a table it lacks. Like every fixture of that base it runs only when a test server is configured.
	/// </summary>
	[TestFixture]
	[NonParallelizable]
	public class BlockchainDatabaseCompletionTests : BaseTestFixture {

		[Test]
		public void CompletingAnExistingBlockchainDatabaseKeepsItsRowsAndAddsAMissingTable() {
			// A generated database with one row beyond its priming data, and without one of its tables
			var connectionString = GetConnectionString(DBMSType.SQLServer);
			var databaseName = new SqlConnectionStringBuilder(connectionString).InitialCatalog;
			var dac = new MSSQLDAC(connectionString);
			dac.ExecuteNonQuery("INSERT INTO [Branch] (ID, ForkHeight, TimeStampUnix, TimeStampUtc, RowState) VALUES (77, 5, 0, GETUTCDATE(), 0)");
			dac.ExecuteNonQuery("DROP TABLE [Text]");
			var branches = dac.ExecuteScalar<int>("SELECT COUNT(*) FROM [Branch]");

			// Append
			new BlockchainSQLDatabaseManagerMSSQL().CompleteApplicationDatabase(connectionString, DatabaseGenerationDataPolicy.PrimingData, databaseName);

			// Every branch is still there, the extra one included, and the table is back
			Assert.That(dac.ExecuteScalar<int>("SELECT COUNT(*) FROM [Branch]"), Is.EqualTo(branches));
			Assert.That(dac.ExecuteScalar<int>("SELECT COUNT(*) FROM [Branch] WHERE ID = 77"), Is.EqualTo(1));
			Assert.That(dac.GetSchema().Tables.Select(table => table.Name), Does.Contain("Text"));
			Assert.That(BlockchainDatabase.NewDAC(dac).IsValidSchema(), Is.True);
		}
	}
}
