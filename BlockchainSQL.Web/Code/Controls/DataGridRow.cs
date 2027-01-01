// Copyright (c) Herman Schoenfeld 2018 - Present. All rights reserved. (https://sphere10.com/products/blockchainsql)
// Author: Herman Schoenfeld <herman@sphere10.com>
//
// Distributed under the GPLv3 software license, see the accompanying file LICENSE
// or visit https://github.com/HermanSchoenfeld/blockchainsql/blob/master/LICENSE
//
// This notice must not be removed when duplicating this file or its contents, in whole or in part.

namespace BlockchainSQL.Web {
	/// <summary>One row of a <see cref="DataGridPage"/>.</summary>
	/// <param name="Key">The value that identifies the row, which is posted when its panel opens. Null when the grid has no panel.</param>
	/// <param name="Item">The values of the row as the columns name them.</param>
	public record DataGridRow(string Key, object Item);
}
