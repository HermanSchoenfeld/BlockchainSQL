// Copyright (c) Herman Schoenfeld 2018 - Present. All rights reserved. (https://sphere10.com/products/blockchainsql)
// Author: Herman Schoenfeld <herman@sphere10.com>
//
// Distributed under the GPLv3 software license, see the accompanying file LICENSE
// or visit https://github.com/HermanSchoenfeld/blockchainsql/blob/master/LICENSE
//
// This notice must not be removed when duplicating this file or its contents, in whole or in part.

using System.Linq;
using BlockchainSQL.DataAccess;
using NUnit.Framework;
using Sphere10.Framework;
using Sphere10.Framework.Data;

namespace BlockchainSQL.NUnit {
	/// <summary>
	/// Sorts blocks on the scratch SQL Server database of <see cref="BaseTestFixture"/>. Like every fixture of that base it runs only when a
	/// test server is configured.
	/// </summary>
	[TestFixture]
	[NonParallelizable]
	public class BlockSortingTests : BaseTestFixture {

		// The columns that the web explorer's list of blocks offers for sorting
		[TestCase("Height")]
		[TestCase("TimeStampUtc")]
		[TestCase("Size")]
		[TestCase("TransactionCount")]
		[TestCase("OutputsBTC")]
		[TestCase("RewardBTC")]
		[TestCase("FeesBTC")]
		[TestCase("Nonce")]
		public void TheDatabaseSortsByEveryColumnTheExplorerOffers(string column) {
			var dac = BlockchainDatabase.NewDAC(new MSSQLDAC(GetConnectionString(DBMSType.SQLServer)));
			foreach (var direction in new[] { SortDirection.Ascending, SortDirection.Descending })
				Assert.That(() => dac.GetBlocks(10, 0, [new SortOption(column, direction)]).ToArray(), Throws.Nothing);
		}
	}
}
