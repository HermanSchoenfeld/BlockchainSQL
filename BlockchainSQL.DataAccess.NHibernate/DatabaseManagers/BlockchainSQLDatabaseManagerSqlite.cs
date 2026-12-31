// Copyright (c) Herman Schoenfeld 2018 - Present. All rights reserved. (https://sphere10.com/products/blockchainsql)
// Author: Herman Schoenfeld <herman@sphere10.com>
//
// Distributed under the GPLv3 software license, see the accompanying file LICENSE 
// or visit https://github.com/HermanSchoenfeld/blockchainsql/blob/master/LICENSE
//
// This notice must not be removed when duplicating this file or its contents, in whole or in part.

using BlockchainSQL.DataAccess.NHibernate.Mappings;
using FluentNHibernate.Cfg;
using FluentNHibernate.Cfg.Db;
using NHibernate;
using NHibernate.Cfg;
using NHibernate.Event;
using NHibernate.Tool.hbm2ddl;
using Sphere10.Framework;
using Sphere10.Framework.Data;
using Sphere10.Framework.Data.NHibernate;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BlockchainSQL.Web.DataAccess;


namespace BlockchainSQL.DataAccess.NHibernate {
	public class BlockchainSQLDatabaseManagerSqlite : ApplicationDatabaseManagerBase {

		public BlockchainSQLDatabaseManagerSqlite()
			: base(new SqliteDatabaseManager()) {
		}

		/// <summary>Sqlite.</summary>
		protected override DBMSType DBMSType => DBMSType.Sqlite;

		protected override IDataGenerator CreateDataGenerator(ISessionFactory sessionFactory, string databaseName, DatabaseGenerationDataPolicy policy)
			=> policy switch {
				DatabaseGenerationDataPolicy.NoData => new EmptyDataGenerator(),
				_ => throw new NotSupportedException()
			};

		protected override FluentConfiguration GetFluentConfig(string connectionString)
			=> Fluently
					.Configure()
					.Database(() => {
						string filename, password;
						filename = Tools.Sqlite.GetFilePathFromConnectionString(connectionString, out password);
						if (!string.IsNullOrEmpty(password)) {
							return SQLiteConfiguration.Standard.UsingFileWithPassword(filename, password);
						}
						return SQLiteConfiguration.Standard.UsingFile(filename);
					})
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
			string filename, password;
			filename = Tools.Sqlite.GetFilePathFromConnectionString(connectionString, out password);
			if (File.Exists(filename))
				File.Delete(filename);
		}
	}
}
