// Copyright (c) Herman Schoenfeld 2018 - Present. All rights reserved. (https://sphere10.com/products/blockchainsql)
// Author: Herman Schoenfeld <herman@sphere10.com>
//
// Distributed under the GPLv3 software license, see the accompanying file LICENSE
// or visit https://github.com/HermanSchoenfeld/blockchainsql/blob/master/LICENSE
//
// This notice must not be removed when duplicating this file or its contents, in whole or in part.

using System.IO;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;
using Sphere10.Framework;

namespace BlockchainSQL.Web {
	/// <summary>A window inside the page whose content is loaded each time it opens. An element with <c>data-popup-open="ID"</c> opens it.</summary>
	/// <remarks>The server writes a hidden element with the options. The script <c>wwwroot/js/site/controls.js</c> builds the window.</remarks>
	public class RemotePopup : IHtmlContent {

		/// <summary>The id that opens the window.</summary>
		public string ID { get; set; }

		/// <summary>The address that returns the content.</summary>
		public string Url { get; set; }

		/// <summary>The title of the window.</summary>
		public string Title { get; set; }

		/// <summary>The width in pixels. A narrower screen makes the window narrower.</summary>
		public int Width { get; set; }

		/// <summary>The height in pixels. A lower screen makes the window lower.</summary>
		public int Height { get; set; }

		/// <summary>Writes the element that holds the options.</summary>
		public void WriteTo(TextWriter writer, HtmlEncoder encoder) {
			Guard.Ensure(!string.IsNullOrWhiteSpace(ID), "A popup needs an ID");
			var element = new TagBuilder("div");
			element.Attributes["id"] = ID;
			element.Attributes["hidden"] = "hidden";
			element.Attributes["data-popup-url"] = Url;
			element.Attributes["data-popup-title"] = Title;
			element.Attributes["data-popup-width"] = Width.ToString();
			element.Attributes["data-popup-height"] = Height.ToString();
			element.WriteTo(writer, encoder);
		}
	}
}
