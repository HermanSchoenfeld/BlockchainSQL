// Copyright (c) Herman Schoenfeld 2018 - Present. All rights reserved. (https://sphere10.com/products/blockchainsql)
// Author: Herman Schoenfeld <herman@sphere10.com>
//
// Distributed under the GPLv3 software license, see the accompanying file LICENSE
// or visit https://github.com/HermanSchoenfeld/blockchainsql/blob/master/LICENSE
//
// This notice must not be removed when duplicating this file or its contents, in whole or in part.

namespace BlockchainSQL.Web {
	/// <summary>One column of a <see cref="DataGrid"/>.</summary>
	public class DataGridColumn {

		/// <summary>The row property the column shows, and the name it sorts by. Empty for a column that only shows <see cref="Html"/>.</summary>
		public string Name { get; set; } = string.Empty;

		/// <summary>The text of the header, or null to show <see cref="Name"/>.</summary>
		public string Header { get; set; }

		/// <summary>Whether a click on the header sorts by this column.</summary>
		public bool Sortable { get; set; }

		/// <summary>Whether the column is hidden until the visitor ticks it in the column chooser.</summary>
		public bool Hidden { get; set; }

		/// <summary>Whether the right edge of the header can be dragged.</summary>
		public bool Resizable { get; set; }

		/// <summary>The width in pixels. Columns that leave room in the grid share it in proportion to their widths.</summary>
		public int Width { get; set; }

		/// <summary>The narrowest width in pixels that dragging allows, or null for <see cref="Width"/>.</summary>
		public int? MinWidth { get; set; }

		/// <summary>Markup that every row shows in this column, or null to show the row's value.</summary>
		public string Html { get; set; }

		/// <summary>The script function that returns the cell's markup for a row, or null to show the row's value.</summary>
		public string FormatFunction { get; set; }
	}
}
