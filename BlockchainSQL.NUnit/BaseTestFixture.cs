// Copyright (c) Herman Schoenfeld 2018 - Present. All rights reserved. (https://sphere10.com/products/blockchainsql)
// Author: Herman Schoenfeld <herman@sphere10.com>
//
// Distributed under the GPLv3 software license, see the accompanying file LICENSE 
// or visit https://github.com/HermanSchoenfeld/blockchainsql/blob/master/LICENSE
//
// This notice must not be removed when duplicating this file or its contents, in whole or in part.

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using BlockchainSQL.DataAccess;
using BlockchainSQL.DataAccess.NHibernate;
using BlockchainSQL.DataObjects;
using NUnit.Framework;
using Sphere10.Framework;
using Sphere10.Framework.Application;
using Sphere10.Framework.Data;

namespace BlockchainSQL.NUnit
{

    public abstract class BaseTestFixture {
        private readonly IDictionary<DBMSType, string> _connectionStrings;
        private ISettingsProvider _previousSettings;
        private string _settingsDirectory;

        public BaseTestFixture() {
            _connectionStrings = new Dictionary<DBMSType, string>();
        }

        [OneTimeSetUp]
        protected virtual void Setup() {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("BLOCKCHAINSQL_TEST_SQLSERVER_CONNECTION_STRING")))
                Assert.Ignore("Set BLOCKCHAINSQL_TEST_SQLSERVER_CONNECTION_STRING to a SQL Server connection with create/drop database permission.");

            // BizLogicScope requires global settings, so isolate them from the workstation's configuration.
            Tools.Exceptions.ExecuteIgnoringException(() => _previousSettings = GlobalSettings.Provider);
            _settingsDirectory = Path.Combine(Path.GetTempPath(), "BlockchainSQL.Tests", Guid.NewGuid().ToString("N"));
            GlobalSettings.Provider = new CachedSettingsProvider(new DirectoryFileSettingsProvider(_settingsDirectory));
            _connectionStrings.Add(DBMSType.SQLServer, CreateDatabase(DBMSType.SQLServer));            
        }

        [OneTimeTearDown]
        protected virtual void Teardown() {
            foreach (var item in _connectionStrings) {
                Tools.Exceptions.ExecuteIgnoringException(() => DropDatabase(item.Key, item.Value));
            }
            if (_settingsDirectory != null) {
                GlobalSettings.Provider = _previousSettings;
                if (Directory.Exists(_settingsDirectory))
                    Directory.Delete(_settingsDirectory, true);
                _settingsDirectory = null;
            }
        }

        protected virtual UnitTestScope EnterTestScope(DBMSType dbmsType) {
            if (!_connectionStrings.ContainsKey(dbmsType))
                throw new NotSupportedException(dbmsType.ToString());

            return new UnitTestScope(dbmsType, _connectionStrings[dbmsType]);
        }

        /// <summary>The connection string of the fixture's scratch database on an engine.</summary>
        protected string GetConnectionString(DBMSType dbmsType) => _connectionStrings[dbmsType];

        protected static string CreateDatabase(DBMSType dbms) {
            switch (dbms) {
                case DBMSType.SQLServer:
                    return CreateMSSQLDatabase();
                case DBMSType.Sqlite:
                    return CreateSqliteDatabase();
                default:
                    throw new NotSupportedException(dbms.ToString());
            }
        }

        protected static void DropDatabase(DBMSType dbmsType, string connectionString) {
            var dbCreator = NewDatabaseManager(dbmsType);
            Task.Run(() => dbCreator.DropDatabase(connectionString)).Wait();
        }

        private static string CreateMSSQLDatabase() {
            // An explicit live-service run owns only the uniquely named database it creates.
            var configuredConnection = Environment.GetEnvironmentVariable("BLOCKCHAINSQL_TEST_SQLSERVER_CONNECTION_STRING");
            if (string.IsNullOrWhiteSpace(configuredConnection))
                Assert.Ignore("Set BLOCKCHAINSQL_TEST_SQLSERVER_CONNECTION_STRING to a SQL Server connection with create/drop database permission.");

            var dbName = Guid.NewGuid().ToStrictAlphaString().ToUpperInvariant();
            var connStringBuilder = new SqlConnectionStringBuilder(configuredConnection);
            connStringBuilder.InitialCatalog = dbName;
            var dbCreator = NewDatabaseManager(DBMSType.SQLServer);

            // The optional data directory keeps the scratch database's files off the server's default drive
            var dataDirectory = Environment.GetEnvironmentVariable("BLOCKCHAINSQL_TEST_SQLSERVER_DATA_DIRECTORY");
            if (string.IsNullOrWhiteSpace(dataDirectory))
                Task.Run(() => dbCreator.CreateEmptyDatabase(connStringBuilder.ToString())).Wait();
            else
                new MSSQLDAC(configuredConnection).ExecuteNonQuery(
                    $"CREATE DATABASE [{dbName}] ON (NAME = '{dbName}', FILENAME = '{Path.Combine(dataDirectory, dbName + ".mdf")}') " +
                    $"LOG ON (NAME = '{dbName}_log', FILENAME = '{Path.Combine(dataDirectory, dbName + ".ldf")}')"
                );
            Task.Run(() => dbCreator.CreateApplicationDatabase(connStringBuilder.ToString(), DatabaseGenerationDataPolicy.PrimingData, dbName)).Wait();
            return connStringBuilder.ToString();
        }


        private static string CreateSqliteDatabase() {
            throw new NotImplementedException();
        }

        private static IDatabaseManager NewDatabaseManager(DBMSType dbmsType) {
            // These persistence fixtures exercise the existing managers without process-wide application settings.
            return dbmsType switch {
                DBMSType.SQLServer => new BlockchainSQLDatabaseManagerMSSQL(),
                DBMSType.Sqlite => new BlockchainSQLDatabaseManagerSqlite(),
                _ => throw new NotSupportedException(dbmsType.ToString())
            };
        }

        protected virtual void AssertBlockchain(ApplicationDAC dac, params string[] blockHashes) {
            AssertBlockchainSegment(dac, (long)KnownBranches.MainChain, 0, blockHashes.Length - 1, blockHashes);
        }

        protected virtual void AssertBlockchainSegment(ApplicationDAC dac, long branchID, long fromBlockHeight, long toBlockHeight,  params string[] blockHashes) {
            var blocks = dac
                .Select(
                    "Block",
                    new[] {"Hash"},
                    whereClause: "BranchID = {0} AND Height >= {1} AND Height <= {2}".FormatWith(branchID, fromBlockHeight, toBlockHeight),
                    orderByClause: "Height ASC"
                ).Rows.Cast<DataRow>().ToArray();
            Assert.That(blocks.Length, Is.EqualTo(blockHashes.Length));
            for (var i = 0; i < blocks.Length; i++)
                Assert.That(blocks[i].Get<byte[]>("Hash"), Is.EqualTo(TestHelper.ToHashBytes(blockHashes[i])));
        }
    }
}
