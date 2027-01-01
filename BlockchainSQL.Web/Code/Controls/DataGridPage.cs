// Copyright (c) Herman Schoenfeld 2018 - Present. All rights reserved. (https://sphere10.com/products/blockchainsql)
// Author: Herman Schoenfeld <herman@sphere10.com>
//
// Distributed under the GPLv3 software license, see the accompanying file LICENSE
// or visit https://github.com/HermanSchoenfeld/blockchainsql/blob/master/LICENSE
//
// This notice must not be removed when duplicating this file or its contents, in whole or in part.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Sphere10.Framework;

namespace BlockchainSQL.Web {
	/// <summary>What the server answers to a <see cref="DataGridRequest"/>.</summary>
	/// <param name="Page">The page the rows belong to, counted from 1.</param>
	/// <param name="PageCount">The number of pages, or null when the grid shows all its rows without pages.</param>
	/// <param name="Rows">The rows in display order.</param>
	public record DataGridPage(int Page, int? PageCount, DataGridRow[] Rows) {

		/// <summary>Creates the answer from rows that the database already sorted and cut to the requested page.</summary>
		/// <param name="request">The request that is answered.</param>
		/// <param name="items">The rows of the page.</param>
		/// <param name="itemCount">The number of rows on all pages together.</param>
		/// <param name="map">Turns a row into the values the browser receives.</param>
		public static DataGridPage FromPage<T>(DataGridRequest request, IEnumerable<T> items, int itemCount, Func<T, object> map) {
			var pageSize = Math.Max(request.PageSize, 1);
			return new DataGridPage(request.Page, (int)Math.Ceiling(itemCount / (double)pageSize), items.Select(item => new DataGridRow(null, map(item))).ToArray());
		}

		/// <summary>Creates the answer from all rows of a grid without pages, and sorts them.</summary>
		/// <param name="items">All rows.</param>
		/// <param name="sortOptions">The order.</param>
		/// <param name="map">Turns a row into the values the browser receives.</param>
		/// <param name="key">Returns the value that identifies a row.</param>
		public static DataGridPage FromAll<T>(IEnumerable<T> items, IEnumerable<SortOption> sortOptions, Func<T, object> map, Func<T, object> key) {
			var rows = items.Select(item => (Item: item, Mapped: map(item))).ToArray();
			IOrderedEnumerable<(T Item, object Mapped)> ordered = null;
			foreach (var option in sortOptions.Where(option => option.Direction != SortDirection.None)) {
				// Each further column decides between the rows that the columns before it left equal
				object Value((T Item, object Mapped) row) => GetSortValue(row.Item, row.Mapped, option.Name);
				var descending = option.Direction == SortDirection.Descending;
				ordered = (ordered, descending) switch {
					(null, false) => rows.OrderBy(Value),
					(null, true) => rows.OrderByDescending(Value),
					(_, false) => ordered.ThenBy(Value),
					(_, true) => ordered.ThenByDescending(Value)
				};
			}
			return new DataGridPage(1, null, (ordered ?? rows.AsEnumerable()).Select(row => new DataGridRow(key(row.Item)?.ToString(), row.Mapped)).ToArray());
		}

		/// <summary>Returns the value a row sorts by.</summary>
		/// <remarks>
		/// The row's own property comes first, since the mapped one is usually text, which would put 10 before 9. Columns that exist only
		/// for display, such as the address of an input's payer, sort by what they show.
		/// </remarks>
		private static object GetSortValue(object item, object mapped, string name) {
			const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.IgnoreCase;
			if (item.GetType().GetProperty(name, flags) is { } own && typeof(IComparable).IsAssignableFrom(Nullable.GetUnderlyingType(own.PropertyType) ?? own.PropertyType))
				return own.GetValue(item);
			var shown = mapped.GetType().GetProperty(name, flags);
			Guard.Argument(shown != null, nameof(name), $"The rows have no column '{name}'");
			return shown.GetValue(mapped);
		}
	}
}
