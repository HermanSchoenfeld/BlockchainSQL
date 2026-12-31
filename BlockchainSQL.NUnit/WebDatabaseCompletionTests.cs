// Copyright (c) Herman Schoenfeld 2018 - Present. All rights reserved. (https://sphere10.com/products/blockchainsql)
// Author: Herman Schoenfeld <herman@sphere10.com>
//
// Distributed under the GPLv3 software license, see the accompanying file LICENSE
// or visit https://github.com/HermanSchoenfeld/blockchainsql/blob/master/LICENSE
//
// This notice must not be removed when duplicating this file or its contents, in whole or in part.

using System;
using System.IO;
using System.Linq;
using BlockchainSQL.Web.DataAccess;
using NUnit.Framework;
using Sphere10.Framework.Data;

namespace BlockchainSQL.NUnit {
	/// <summary>
	/// Checks, on a scratch Sqlite file, that completing an existing web database (Append) keeps its rows and creates the tables it lacks.
	/// It needs no database server. <see cref="BlockchainDatabaseCompletionTests"/> checks the same on SQL Server.
	/// </summary>
	[TestFixture]
	public class WebDatabaseCompletionTests {
		private string _folder;

		/// <summary>Creates the scratch folder of one test.</summary>
		[SetUp]
		public void CreateFolder() {
			// A new folder for each test, below the temporary folder
			_folder = Path.Combine(Path.GetTempPath(), "BlockchainSQL.Tests", Guid.NewGuid().ToString("N"));
			Directory.CreateDirectory(_folder);
		}

		/// <summary>Removes the scratch folder of one test.</summary>
		[TearDown]
		public void DeleteFolder() {
			// Pooled connections keep the database file open
			Tools.Sqlite.ClearAllPools();
			if (Directory.Exists(_folder))
				Directory.Delete(_folder, true);
		}

		[Test]
		public void CompletingAnExistingWebDatabaseKeepsItsRowsAndAddsTheMissingTables() {
			// A web database that holds one of its five tables, with one logged query
			var path = Path.Combine(_folder, "web.db");
			var dac = Tools.Sqlite.Create(path);
			dac.ExecuteNonQuery(
				"CREATE TABLE ExecutedQuery (ID INTEGER PRIMARY KEY AUTOINCREMENT, Query TEXT, PageNumber INT, PageSize INT, IP TEXT, " +
				"ExecutedOn DATETIME, ExecutionDurationMS BIGINT)"
			);
			dac.ExecuteNonQuery("INSERT INTO ExecutedQuery (Query, PageNumber, PageSize, IP) VALUES ('SELECT 1 AS One', 0, 10, '192.0.2.1')");

			// Append
			new WebDatabaseManagerSqlite().CompleteApplicationDatabase(Tools.Sqlite.ToConnectionString(path), DatabaseGenerationDataPolicy.PrimingData, "web");

			// The query is still there, and the other tables exist now
			Assert.That(File.Exists(path), Is.True);
			Assert.That(dac.ExecuteScalar<long>("SELECT COUNT(*) FROM ExecutedQuery"), Is.EqualTo(1));
			Assert.That(
				dac.GetSchema().Tables.Select(table => table.Name),
				Is.SupersetOf(new[] { "ExecutedQuery", "QueryCategory", "SavedQuery", "SavedQueryLoad", "TemplateQuery" })
			);
		}
	}
}
