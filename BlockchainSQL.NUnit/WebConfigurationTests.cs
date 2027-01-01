// Copyright (c) Herman Schoenfeld 2018 - Present. All rights reserved. (https://sphere10.com/products/blockchainsql)
// Author: Herman Schoenfeld <herman@sphere10.com>
//
// Distributed under the GPLv3 software license, see the accompanying file LICENSE
// or visit https://github.com/HermanSchoenfeld/blockchainsql/blob/master/LICENSE
//
// This notice must not be removed when duplicating this file or its contents, in whole or in part.

using BlockchainSQL.Web.Code;
using NUnit.Framework;
using Sphere10.Framework.Data;

namespace BlockchainSQL.NUnit {
	/// <summary>
	/// The check that keeps the web explorer from saving a database it cannot use. Runs on the scratch SQL Server database of
	/// <see cref="BaseTestFixture"/>, so only when a test server is configured.
	/// </summary>
	[TestFixture]
	[NonParallelizable]
	public class WebConfigurationTests : BaseTestFixture {

		[Test]
		public void ABlockchainDatabaseIsToldFromOneWithoutItsTables() {
			var connectionString = GetConnectionString(DBMSType.SQLServer);
			Assert.That(DatabaseManager.HasTable(connectionString, "Block"), Is.True);
			Assert.That(DatabaseManager.HasTable(connectionString, "QueryCategory"), Is.False);
		}
	}
}
