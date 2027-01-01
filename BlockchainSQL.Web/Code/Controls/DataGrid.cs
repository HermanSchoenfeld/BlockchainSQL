// Copyright (c) Herman Schoenfeld 2018 - Present. All rights reserved. (https://sphere10.com/products/blockchainsql)
// Author: Herman Schoenfeld <herman@sphere10.com>
//
// Distributed under the GPLv3 software license, see the accompanying file LICENSE
// or visit https://github.com/HermanSchoenfeld/blockchainsql/blob/master/LICENSE
//
// This notice must not be removed when duplicating this file or its contents, in whole or in part.

using System.Collections.Generic;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;
using Sphere10.Framework;

namespace BlockchainSQL.Web {
	/// <summary>A table of rows that the browser loads from the server page by page. A view renders it with <c>@(new DataGrid { ... })</c>.</summary>
	/// <remarks>
	/// The server writes one empty element that carries these options. The script <c>wwwroot/js/site/controls.js</c> builds the table in it,
	/// posts a <see cref="DataGridRequest"/> to <see cref="Url"/> and shows the <see cref="DataGridPage"/> that comes back.
	/// </remarks>
	public class DataGrid : IHtmlContent {
		private static readonly JsonSerializerOptions ClientOptions = new() {
			PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
			DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
		};

		/// <summary>The id of the grid's element.</summary>
		[JsonIgnore]
		public string ID { get; set; }

		/// <summary>The address that returns a page of rows.</summary>
		public string Url { get; set; }

		/// <summary>The number of rows in a page.</summary>
		public int PageSize { get; set; } = DataGridRequest.DefaultPageSize;

		/// <summary>Whether a click on a row selects it, which raises the script event <c>rowselected</c> with the row.</summary>
		public bool Selectable { get; set; }

		/// <summary>Whether the rows can be sorted by several columns at once.</summary>
		public bool MultipleSort { get; set; }

		/// <summary>Whether the browser remembers the page, the order and the columns until it is closed.</summary>
		public bool Remember { get; set; }

		/// <summary>The columns in display order.</summary>
		public IEnumerable<DataGridColumn> Columns { get; set; } = [];

		/// <summary>The panel that opens below a row, or null for none.</summary>
		public DataGridDetail Detail { get; set; }

		/// <summary>Writes the element that the script turns into the grid.</summary>
		public void WriteTo(TextWriter writer, HtmlEncoder encoder) {
			Guard.Ensure(!string.IsNullOrWhiteSpace(ID), "A data grid needs an ID");
			var element = new TagBuilder("div");
			element.AddCssClass("bs-grid");
			element.Attributes["id"] = ID;
			element.Attributes["data-grid"] = JsonSerializer.Serialize(this, ClientOptions);
			element.WriteTo(writer, encoder);
		}
	}
}
