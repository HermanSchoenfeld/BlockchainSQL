// Copyright (c) Herman Schoenfeld 2018 - Present. All rights reserved. (https://sphere10.com/products/blockchainsql)
// Author: Herman Schoenfeld <herman@sphere10.com>
//
// Distributed under the GPLv3 software license, see the accompanying file LICENSE
// or visit https://github.com/HermanSchoenfeld/blockchainsql/blob/master/LICENSE
//
// This notice must not be removed when duplicating this file or its contents, in whole or in part.

namespace BlockchainSQL.Web {
	/// <summary>A panel that opens below a row of a <see cref="DataGrid"/> and is loaded from the server the first time.</summary>
	public class DataGridDetail {

		/// <summary>The class of the element in the row that opens and closes the panel.</summary>
		public string ButtonClass { get; set; }

		/// <summary>The address that returns the panel's markup. The row's key is posted to it as <c>key</c>.</summary>
		public string Url { get; set; }
	}
}
