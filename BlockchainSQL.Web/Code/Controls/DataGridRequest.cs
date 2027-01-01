// Copyright (c) Herman Schoenfeld 2018 - Present. All rights reserved. (https://sphere10.com/products/blockchainsql)
// Author: Herman Schoenfeld <herman@sphere10.com>
//
// Distributed under the GPLv3 software license, see the accompanying file LICENSE
// or visit https://github.com/HermanSchoenfeld/blockchainsql/blob/master/LICENSE
//
// This notice must not be removed when duplicating this file or its contents, in whole or in part.

using System;
using System.Linq;
using Sphere10.Framework;

namespace BlockchainSQL.Web {
	/// <summary>What a <see cref="DataGrid"/> asks the server for: a page and an order.</summary>
	public class DataGridRequest {
		/// <summary>The number of rows in a page when the request names none.</summary>
		public const int DefaultPageSize = 10;

		/// <summary>The page, counted from 1.</summary>
		public int Page { get; set; } = 1;

		/// <summary>The number of rows in a page.</summary>
		public int PageSize { get; set; } = DefaultPageSize;

		/// <summary>The names of the columns to sort by, the most significant first.</summary>
		public string[] SortNames { get; set; }

		/// <summary>The direction of each name in <see cref="SortNames"/>: <c>asc</c> or <c>desc</c>.</summary>
		public string[] SortDirections { get; set; }

		/// <summary>The order the visitor chose, or <paramref name="defaultSort"/> when none was chosen.</summary>
		public SortOption[] GetSortOptions(SortOption defaultSort) {
			var chosen = (SortNames ?? []).Zip(SortDirections ?? [], (name, direction) => new SortOption(name, ParseDirection(direction))).ToArray();
			return chosen.Length > 0 ? chosen : [defaultSort];
		}

		private static SortDirection ParseDirection(string direction)
			=> direction?.ToUpperInvariant() switch {
				"ASC" => SortDirection.Ascending,
				"DESC" => SortDirection.Descending,
				_ => SortDirection.None
			};
	}
}
