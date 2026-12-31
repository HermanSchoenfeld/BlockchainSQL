// Copyright (c) Herman Schoenfeld 2018 - Present. All rights reserved. (https://sphere10.com/products/blockchainsql)
// Author: Herman Schoenfeld <herman@sphere10.com>
//
// Distributed under the GPLv3 software license, see the accompanying file LICENSE
// or visit https://github.com/HermanSchoenfeld/blockchainsql/blob/master/LICENSE
//
// This notice must not be removed when duplicating this file or its contents, in whole or in part.

using System;
using System.Linq;
using NHibernate.Tool.hbm2ddl;
using Sphere10.Framework;
using Sphere10.Framework.Data;
using Sphere10.Framework.Data.NHibernate;

namespace BlockchainSQL.Web.DataAccess {

	/// <summary>
	/// Base of the database managers of BlockchainSQL, for the blockchain database and for the web database. It adds one operation to
	/// those of <see cref="NHDatabaseManagerBase"/>: completing a database that already exists, which creates what the mapped schema
	/// lacks and leaves every table and row in place. It lives in this project because every data access project references it.
	/// </summary>
	public abstract class ApplicationDatabaseManagerBase : NHDatabaseManagerBase {

		/// <summary>Creates the manager over the engine's own database manager, which creates and drops the empty database.</summary>
		protected ApplicationDatabaseManagerBase(IDatabaseManager internalDatabaseManager)
			: base(internalDatabaseManager) {
		}

		/// <summary>The engine of the databases this manager works with.</summary>
		protected abstract DBMSType DBMSType { get; }

		/// <summary>
		/// Completes an existing database: creates the tables, columns and keys that the mapped schema has and the database lacks. No table
		/// is dropped and no row is changed or deleted. This is what Append does when a database is generated over an existing one.
		/// </summary>
		/// <remarks>
		/// A database that holds none of the application's tables is generated in full, with its priming data, as
		/// <see cref="NHDatabaseManagerBase.CreateApplicationDatabase"/> does. A database that holds some of them gets no priming data,
		/// because its rows are kept as they are. Until version 1.2 Append ran the full generation in both cases, which dropped every table.
		/// </remarks>
		public virtual void CompleteApplicationDatabase(string connectionString, DatabaseGenerationDataPolicy dataPolicy, string databaseName) {
			// A database without any of the application's tables has nothing to keep, so it is generated in full
			var configuration = GetFluentConfig(connectionString).BuildConfiguration();
			var mappedTables = configuration.ClassMappings.Select(mapping => mapping.Table.Name.Trim('`', '[', ']', '"'));
			var existingTables = DACFactory.CreateDAC(DBMSType, connectionString).GetSchema().Tables.Select(table => table.Name).ToArray();
			if (!mappedTables.Any(table => existingTables.Contains(table, StringComparer.OrdinalIgnoreCase))) {
				CreateApplicationDatabase(connectionString, dataPolicy, databaseName);
				return;
			}

			// Otherwise only what is missing is created. The schema update of NHibernate never drops or alters what exists.
			var schemaUpdate = new SchemaUpdate(configuration);
			schemaUpdate.Execute(false, true);
			if (schemaUpdate.Exceptions.Count > 0)
				throw new SoftwareException(
					schemaUpdate.Exceptions[0],
					"The database could not be completed. No existing table or row was changed. {0}",
					schemaUpdate.Exceptions[0].Message
				);
			OnDatabaseSchemasCreated(connectionString);
		}
	}
}
