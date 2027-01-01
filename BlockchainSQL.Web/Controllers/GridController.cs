// Copyright (c) Herman Schoenfeld 2018 - Present. All rights reserved. (https://sphere10.com/products/blockchainsql)
// Author: Herman Schoenfeld <herman@sphere10.com>
//
// Distributed under the GPLv3 software license, see the accompanying file LICENSE
// or visit https://github.com/HermanSchoenfeld/blockchainsql/blob/master/LICENSE
//
// This notice must not be removed when duplicating this file or its contents, in whole or in part.

using System.Threading.Tasks;
using BlockchainSQL.Web.Code;
using Sphere10.Framework;
using Microsoft.AspNetCore.Mvc;

namespace BlockchainSQL.Web.Controllers {
	/// <summary>Returns the rows of the explorer's grids.</summary>
	public class GridController : BaseController {

		/// <summary>A page of blocks, the newest first unless the visitor chose an order.</summary>
		public async Task<ActionResult> Blocks(DataGridRequest request) {
			var repo = DatabaseManager.GetBlockchainRepository();
			var blocks = await repo.GetBlocks(request.Page - 1, request.PageSize, request.GetSortOptions(new SortOption("ID", SortDirection.Descending)));
			return Json(DataGridPage.FromPage(request, blocks, await repo.GetBlockCount(), JSONMappers.MapBlock));
		}

		/// <summary>A page of a block's transactions, in block order unless the visitor chose an order.</summary>
		public async Task<ActionResult> BlockTransactions(string hash, DataGridRequest request) {
			var repo = DatabaseManager.GetBlockchainRepository();
			var transactions = await repo.GetBlockTransactions(hash, request.Page - 1, request.PageSize, request.GetSortOptions(new SortOption("Index", SortDirection.Ascending)));
			return Json(DataGridPage.FromPage(request, transactions, (int)(await repo.GetBlock(hash)).TransactionCount, JSONMappers.MapTransaction));
		}

		/// <summary>All inputs of a transaction.</summary>
		public async Task<ActionResult> TransactionInputs(string txid, DataGridRequest request) {
			var inputs = await DatabaseManager.GetBlockchainRepository().GetTransactionInputs(txid);
			return Json(DataGridPage.FromAll(inputs, request.GetSortOptions(new SortOption("Index", SortDirection.Ascending)), JSONMappers.MapTransactionInput, input => input.ID));
		}

		/// <summary>All outputs of a transaction.</summary>
		public async Task<ActionResult> TransactionOutputs(string txid, DataGridRequest request) {
			var outputs = await DatabaseManager.GetBlockchainRepository().GetTransactionOutputs(txid);
			return Json(DataGridPage.FromAll(outputs, request.GetSortOptions(new SortOption("Index", SortDirection.Ascending)), JSONMappers.MapTransactionOutput, output => output.ScriptId));
		}
	}
}
