// Copyright (c) Herman Schoenfeld 2018 - Present. All rights reserved. (https://sphere10.com/products/blockchainsql)
// Author: Herman Schoenfeld <herman@sphere10.com>
//
// Distributed under the GPLv3 software license, see the accompanying file LICENSE
// or visit https://github.com/HermanSchoenfeld/blockchainsql/blob/master/LICENSE
//
// This notice must not be removed when duplicating this file or its contents, in whole or in part.

using Sphere10.Framework;
using Sphere10.Framework.Data;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;

namespace BlockchainSQL.Server {
	/// <summary>
	/// The review step: the installation as it will be made, one Label: Value line per choice, and whether the service starts once installed.
	/// Connection strings are summarised by database, server and engine, never shown, since they can hold passwords.
	/// </summary>
	public partial class InstallReviewScreen : InstallWizardScreenBase {
		// The longest review, with the web explorer enabled.
		private const int DetailLines = 10;

		public InstallReviewScreen() {
			InitializeComponent();
			// The layout then measures the box by the height set below, not by a preferred height that changes once its row fills.
			_detailsTextBox.AutoSize = false;
		}

		public override int? MeasureHeight(int width) {
			// PreferredHeight is one line with the box's border, known before its handle exists, unlike Height less ClientSize.Height.
			var height = (DetailLines - 1) * _detailsTextBox.Font.Height + _detailsTextBox.PreferredHeight;
			_detailsTextBox.MinimumSize = new Size(0, height);
			_detailsTextBox.Height = height;
			return base.MeasureHeight(width);
		}

		public override Task OnNext() {
			CopyUIToModel();
			return Task.CompletedTask;
		}

		protected override void CopyModelToUI() {
			if (Wizard == null)
				return;
			_startServiceCheckBox.Checked = Model.StartAfterInstall;
			ShowDetails();
		}

		protected override void CopyUIToModel() => Model.StartAfterInstall = _startServiceCheckBox.Checked;

		private void StartServiceCheckBox_CheckedChanged(object sender, EventArgs e) => ShowDetails();

		// The summary follows the check box before Install publishes it to the model.
		private void ShowDetails() {
			if (Wizard == null)
				return;
			var lines = new List<string> {
				$"Installation Directory: {Model.ServiceDirectory}",
				$"Blockchain Database: {DescribeDatabase(Model.ServiceDatabaseSettings.DBMSType, Model.ServiceDatabaseSettings.ConnectionString)}",
				$"Trusted Node: {Model.NodeSettings.IP}, Port {Model.NodeSettings.Port}",
				$"Node Poll Rate: Every {Model.NodeSettings.PollRateSEC} Seconds",
				$"Save Script Instructions: {YesNo(Model.ScannerSettings.StoreScriptData)}",
				$"Memory: {Model.ScannerSettings.MaxMemoryBufferSizeMB} MB",
				Model.WebSettings.Enabled ? $"Web Explorer: Enabled, HTTP Port {Model.WebSettings.Port}" : "Web Explorer: Disabled"
			};
			if (Model.WebSettings.Enabled) {
				lines.Add($"Web Explorer Administrator: {Model.WebSettings.AdminUsername}");
				lines.Add($"Web Database: {DescribeDatabase(Model.WebSettings.WebDBMSType, Model.WebSettings.WebDatabaseConnectionString)}");
				var explorerBlockchain = DescribeDatabase(Model.WebSettings.BlockchainDBMSType, Model.WebSettings.BlockchainDatabaseConnectionString);
				lines.Add($"Web Explorer Blockchain Database: {explorerBlockchain}");
			}
			lines.Add($"Start Windows Service After Installation: {YesNo(_startServiceCheckBox.Checked)}");
			_detailsTextBox.Text = string.Join(Environment.NewLine, lines);
		}

		private static string YesNo(bool value) => value ? "Yes" : "No";

		// "BlockchainSQL On localhost (SQL Server)": the database and server the connection names, and the engine.
		private static string DescribeDatabase(DBMSType dbmsType, string connectionString) {
			var engine = dbmsType.GetDescription();
			var builder = new DbConnectionStringBuilder();
			try {
				builder.ConnectionString = connectionString ?? string.Empty;
			} catch (ArgumentException) {
				return engine;
			}
			var database = FirstValue(builder, "Initial Catalog", "Database");
			var server = FirstValue(builder, "Data Source", "Server", "Host");
			return database == null ? engine
				: server == null ? $"{database} ({engine})"
				: $"{database} On {server} ({engine})";
		}

		private static string FirstValue(DbConnectionStringBuilder builder, params string[] keys)
			=> keys.Select(key => builder.TryGetValue(key, out var value) ? value?.ToString() : null).FirstOrDefault(value => !string.IsNullOrWhiteSpace(value));
	}
}
