// Copyright (c) Herman Schoenfeld 2018 - Present. All rights reserved. (https://sphere10.com/products/blockchainsql)
// Author: Herman Schoenfeld <herman@sphere10.com>
//
// Distributed under the GPLv3 software license, see the accompanying file LICENSE 
// or visit https://github.com/HermanSchoenfeld/blockchainsql/blob/master/LICENSE
//
// This notice must not be removed when duplicating this file or its contents, in whole or in part.

using System;
using System.Linq;
using FluentNHibernate.Cfg;
using FluentNHibernate.Cfg.Db;
using NHibernate;
using NHibernate.Cfg;
using NHibernate.Tool.hbm2ddl;
using Sphere10.Framework.Data;
using BlockchainSQL.DataAccess.NHibernate.Mappings;
using Sphere10.Framework.Data.NHibernate;
using BlockchainSQL.Web.DataAccess;

namespace BlockchainSQL.DataAccess.NHibernate {

	public class BlockchainSQLDatabaseManagerMSSQL : ApplicationDatabaseManagerBase {

		public BlockchainSQLDatabaseManagerMSSQL()
			: base(new MSSQLDatabaseManager()) {
		}

		/// <summary>SQL Server.</summary>
		protected override DBMSType DBMSType => DBMSType.SQLServer;

		protected override IDataGenerator CreateDataGenerator(ISessionFactory sessionFactory, string databaseName, DatabaseGenerationDataPolicy policy)
			=> policy switch {
				DatabaseGenerationDataPolicy.NoData => new EmptyDataGenerator(),
				DatabaseGenerationDataPolicy.PrimingData => new PrimingDataGenerator(sessionFactory, databaseName),
				_ => throw new NotSupportedException()
			};

		protected override void OnDatabaseSchemasCreated(string connectionString) {
			// MSSQL specific optimization
			var mssqlDAC = new MSSQLDAC(connectionString);

			//Optimize Script.ScriptBytesLE (since removed)
			//mssqlDAC.ExecuteNonQuery("sp_tableoption N'Script', 'large value types out of row', 'ON'");

			// Optomize ScriptInstruction.DataLE
			if (mssqlDAC.GetSchema().ContainsTable("ScriptInstruction"))
				mssqlDAC.ExecuteNonQuery("sp_tableoption N'ScriptInstruction', 'large value types out of row', 'ON'");

		}

		protected override FluentConfiguration GetFluentConfig(string connectionString)
			=> Fluently
					.Configure()
					.Database(() =>
						MsSqlConfiguration
							.MsSql2008.Dialect<ExtendedMssqlDialect>()
							.Driver<ExtendedSql2008ClientDriver>()
#if OSX
							.AdoNetBatchSize(0) 
#endif
							.AdoNetBatchSize(1000)
							.ConnectionString(connectionString)
							//.FormatSql()
							//.ShowSql()
							.UseOuterJoin()
							.UseReflectionOptimizer()
					)
					.Mappings(c => c.FluentMappings.AddFromAssemblyOf<TextMap>())
					.Mappings(c => c.FluentMappings.Conventions.Add<CoreConventions>())
					//.Mappings(c => c.FluentMappings.Conventions.Add<AnsiStringConvention>())
					.Mappings(c => c.FluentMappings.Conventions.Add<ForeignKeyConventions>())
					.Mappings(c => c.FluentMappings.Conventions.Add<StringColumnLengthConvention>())
					.Mappings(c => c.FluentMappings.Conventions.Add<BinaryColumnLengthConvention>())
					//.ExposeConfiguration(cfg => new SchemaUpdate(cfg).Execute(false, true))
					//.ExposeConfiguration(c => c.SetInterceptor(new LoggingInterceptor()))
					.ExposeConfiguration(c => c.SetProperty(global::NHibernate.Cfg.Environment.Hbm2ddlKeyWords, "auto-quote"))
					.ExposeConfiguration(SchemaMetadataUpdater.QuoteTableAndColumns);


		protected override void SetCreateDatabaseConfiguration(string connectionString, string databaseName, Configuration configuration) {
			var schemaExport = new SchemaExport(configuration);
			//schemaExport.Drop(false, true);
			schemaExport.Create(false, true);
		}


	}
}
