// Copyright (c) Herman Schoenfeld 2018 - Present. All rights reserved. (https://sphere10.com/products/blockchainsql)
// Author: Herman Schoenfeld <herman@sphere10.com>
//
// Distributed under the GPLv3 software license, see the accompanying file LICENSE
// or visit https://github.com/HermanSchoenfeld/blockchainsql/blob/master/LICENSE
//
// This notice must not be removed when duplicating this file or its contents, in whole or in part.

using System.IO;
using System.Linq;
using System.Text.Encodings.Web;
using BlockchainSQL.Web;
using NUnit.Framework;
using Sphere10.Framework;

namespace BlockchainSQL.NUnit {
	/// <summary>Checks the server side of the web explorer's grid: the order it reads from a request, the pages it counts and the rows it sorts.</summary>
	[TestFixture]
	public class DataGridTests {
		private static readonly SortOption ByIndex = new("Index", SortDirection.Ascending);

		[Test]
		public void TheDefaultOrderAppliesOnlyWhenTheVisitorChoseNone() {
			Assert.That(new DataGridRequest().GetSortOptions(ByIndex), Is.EqualTo(new[] { ByIndex }));

			// Two columns keep the order they were clicked in, each with its own direction
			var chosen = new DataGridRequest { SortNames = ["Value", "Index"], SortDirections = ["desc", "asc"] }.GetSortOptions(ByIndex);
			Assert.That(chosen.Select(x => x.Name), Is.EqualTo(new[] { "Value", "Index" }));
			Assert.That(chosen.Select(x => x.Direction), Is.EqualTo(new[] { SortDirection.Descending, SortDirection.Ascending }));
		}

		[TestCase(0, 0)]
		[TestCase(1, 1)]
		[TestCase(25, 1)]
		[TestCase(26, 2)]
		[TestCase(137, 6)]
		public void PagesAreCountedFromAllRows(int rows, int pages) {
			var page = DataGridPage.FromPage(new DataGridRequest { Page = 2, PageSize = 25 }, new[] { 7 }, rows, x => x);
			Assert.That(page.Page, Is.EqualTo(2));
			Assert.That(page.PageCount, Is.EqualTo(pages));
		}

		[Test]
		public void NumbersSortAsNumbersThoughTheyAreShownAsText() {
			// As text, 10 would come before 9
			Assert.That(Sort(new SortOption("Index", SortDirection.Ascending)), Is.EqualTo(new[] { "2", "9", "10" }));
			Assert.That(Sort(new SortOption("Index", SortDirection.Descending)), Is.EqualTo(new[] { "10", "9", "2" }));
		}

		[Test]
		public void AColumnThatExistsOnlyForDisplaySortsByWhatItShows()
			=> Assert.That(Sort(new SortOption("PayeeDisplay", SortDirection.Ascending), new SortOption("Index", SortDirection.Descending)), Is.EqualTo(new[] { "9", "10", "2" }));

		[Test]
		public void AnUnknownColumnIsRefused()
			=> Assert.That(() => Sort(new SortOption("Nope", SortDirection.Ascending)), Throws.ArgumentException);

		[Test]
		public void TheOptionsSurviveTheMarkupTheyAreWrittenInto() {
			using var writer = new StringWriter();
			new DataGrid { ID = "Blocks", Url = "/rows?a=1&b=2", Columns = [new DataGridColumn { Html = "<b class='x'>\"</b>", Width = 10 }] }.WriteTo(writer, HtmlEncoder.Default);

			// Neither the quotes nor the brackets of a column's markup end the attribute
			var html = writer.ToString();
			Assert.That(html, Does.StartWith("<div class=\"bs-grid\" data-grid=\"").And.EndWith("\" id=\"Blocks\"></div>"));
			Assert.That(html.Count(x => x == '"'), Is.EqualTo(6));
			Assert.That(html.Count(x => x == '<'), Is.EqualTo(2));
		}

		private static string[] Sort(params SortOption[] options) {
			var items = new[] { new Output(10, "a1"), new Output(2, "b1"), new Output(9, "a0") };
			return DataGridPage.FromAll(items, options, x => new { Index = x.Index.ToString(), PayeeDisplay = x.Payee }, x => x.Index).Rows.Select(x => x.Key).ToArray();
		}

		private record Output(long Index, string Payee);
	}
}
