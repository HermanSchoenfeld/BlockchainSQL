// Copyright (c) Herman Schoenfeld 2018 - Present. All rights reserved. (https://sphere10.com/products/blockchainsql)
// Author: Herman Schoenfeld <herman@sphere10.com>
//
// Distributed under the GPLv3 software license, see the accompanying file LICENSE 
// or visit https://github.com/HermanSchoenfeld/blockchainsql/blob/master/LICENSE
//
// This notice must not be removed when duplicating this file or its contents, in whole or in part.

using System;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using BlockchainSQL.DataAccess;
using BlockchainSQL.Processing;
using BlockchainSQL.Web.Code;
using BlockchainSQL.Web.DataAccess;
using Microsoft.Extensions.Caching.Memory;
using NHibernate;
using Sphere10.Framework.Application;
using Sphere10.Framework.Data;

namespace BlockchainSQL.Web.Code {
	public static class DatabaseManager {
		public const string NHSessionFactoryKey = "NHSessionFactory";
		public const string BlockchainSchemaKey = "SchemaKey";
		public const string DataCacheKey = "DataCacheKey";
		public const string BlockchainSchemaQuery =

		#region Query

			@"SELECT
    DISTINCT

    T.name AS[Table Name],
    C.name AS[Column Name],
    C.column_id AS[Column Position],
    UPPER(TY.name)AS[Column Type],
    --C.max_length AS Length,
    --TY.precision as Precision,
    --TY.scale as Scale,
    CASE WHEN A.is_primary_key = 1 THEN 'Y' ELSE NULL END AS[Primary Key],
    CASE WHEN A.is_primary_key = 1 OR A.is_unique = 1 OR A.is_unique_constraint = 1 THEN 'Y' ELSE NULL END AS[Unique],
    CASE WHEN(A.is_primary_key = 0 AND A.is_unique = 0 AND A.is_unique_constraint = 0) OR(A.is_primary_key = 1) OR(A.is_primary_key = 1 OR A.is_unique = 1 OR A.is_unique_constraint = 1) THEN 'Y' ELSE NULL END AS[Indexed],
    CASE WHEN C.is_nullable = 1 THEN 'Y' ELSE NULL END AS[Nullable],
    CASE WHEN B.ReferenceTableName IS NOT NULL THEN B.ReferenceTableName++ '.' + B.ReferenceColumnName ELSE NULL END AS[Foreign Key]

FROM

    sys.tables T LEFT JOIN

    sys.columns C ON T.object_id = C.object_id LEFT JOIN

    sys.types TY ON C.user_type_id = TY.user_type_id LEFT JOIN(
        SELECT

            IC.object_id,
            IC.column_id,
            I.name,
            I.is_primary_key,
            I.is_unique,
            I.is_unique_constraint

        FROM  sys.index_columns IC INNER JOIN

              sys.indexes I on IC.object_id = I.object_id AND IC.index_id = I.index_id
        --WHERE
        --  I.is_unique = 1
    ) A ON T.object_id = A.object_id AND C.column_id = A.column_id LEFT JOIN(
        SELECT

            F.parent_object_id as object_id,
            FC.parent_column_id as column_id,
            F.name AS ForeignKeyName,
            F.delete_referential_action,
            F.update_referential_action,
            OBJECT_NAME(F.referenced_object_id) AS ReferenceTableName,
            COL_NAME(FC.referenced_object_id, FC.referenced_column_id) AS ReferenceColumnName

        FROM

            sys.foreign_keys F INNER JOIN

            sys.foreign_key_columns FC  on FC.constraint_object_id = F.object_id
    ) B ON T.object_id = B.object_id AND C.column_id = B.column_id
ORDER BY

    T.Name, C.column_id";

		#endregion

		
		private static bool _webDbInitialized { get; set; }
		private static bool _blockchainDbInitialized { get; set; }




		// TODO: refactor this out
		public static SiteOptions Options { get; private set; }

		public static bool IsValid => _webDbInitialized && _blockchainDbInitialized;

		public static bool IsConfigured =>
			!string.IsNullOrEmpty(GlobalSettings.Get<WebSettings>().WebDatabaseConnectionString);

		public static ISessionFactory NhSessionFactory { get; private set; }

		public static DataTable BlockchainSchema { get; private set; }

		public static DataCache DataCache { get; private set; }

		public static void InitializeDatabases() {
			var settings = GlobalSettings.Get<WebSettings>();
			InitializeDatabases(settings.WebDBMSType, settings.WebDatabaseConnectionString, settings.BlockchainDatabaseConnectionString);
		}

		/// <summary>Loads both databases and serves them from now on. When either cannot be used this throws, and the explorer stays as it was.</summary>
		public static void InitializeDatabases(DBMSType webDbmsType, string webConnectionString, string blockchainConnectionString) {
			var sessionFactory = WebDatabase.CreateSessionFactory(webDbmsType, webConnectionString);
			var dataCache = new DataCache();
			dataCache.Load(sessionFactory);
			var schema = new MSSQLDAC(blockchainConnectionString).ExecuteQuery(BlockchainSchemaQuery);

			NhSessionFactory = sessionFactory;
			DataCache = dataCache;
			_webDbInitialized = true;
			BlockchainSchema = schema;
			_blockchainDbInitialized = true;
		}

		/// <summary>Whether a SQL Server database has the table, which tells a generated database from an empty or foreign one.</summary>
		public static bool HasTable(string connectionString, string tableName)
			=> new MSSQLDAC(connectionString).GetSchema().Tables.Any(table => table.Name == tableName);

		public static DBBlockchainRepository GetBlockchainRepository() {
			if (!IsConfigured)
				throw new InvalidOperationException("Databases are not configured");
			return new DBBlockchainRepository(GlobalSettings.Get<WebSettings>().BlockchainDatabaseConnectionString);
		}

		public static bool IsValidBlockchainDatabase(DBMSType dbmsType, string server, string database, string username, string password, int? port, out string connectionString) {
			var databaseGenerator = BlockchainDatabase.NewDatabaseManager(dbmsType);
			connectionString = databaseGenerator.GenerateConnectionString(server, database, username, password, port);
			return databaseGenerator.DatabaseExists(connectionString);
		}

		public static bool IsValidWebDatabase(DBMSType dbmsType, string server, string database, string username, string password, int? port, out string connectionString) {
			var databaseGenerator = WebDatabase.NewDatabaseGenerator(dbmsType);
			connectionString = databaseGenerator.GenerateConnectionString(server, database, username, password, port);
			return databaseGenerator.DatabaseExists(connectionString);
		}

		public static async Task<bool> GenerateWebDatabase(DBMSType dbmsType, string server, string database, string username, string password, int? port) {
			var databaseGenerator = WebDatabase.NewDatabaseGenerator(dbmsType);
			var connectionString = databaseGenerator.GenerateConnectionString(server, database, username, password, port);
			if (await Task.Run(() => databaseGenerator.DatabaseExists(connectionString)))
				return false;
			else {
				await Task.Run(() => databaseGenerator.CreateEmptyDatabase(connectionString));
				await Task.Run(() => databaseGenerator.CreateApplicationDatabase(connectionString, DatabaseGenerationDataPolicy.PrimingData, database));
			}
			return true;
		}
	}
}
