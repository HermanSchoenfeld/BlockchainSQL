// Copyright (c) Herman Schoenfeld 2018 - Present. All rights reserved. (https://sphere10.com/products/blockchainsql)
// Author: Herman Schoenfeld <herman@sphere10.com>
//
// Distributed under the GPLv3 software license, see the accompanying file LICENSE
// or visit https://github.com/HermanSchoenfeld/blockchainsql/blob/master/LICENSE
//
// This notice must not be removed when duplicating this file or its contents, in whole or in part.

using BlockchainSQL.Web.DataAccess;
using Sphere10.Framework;
using Sphere10.Framework.Data;
using Sphere10.Framework.Windows.Forms;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BlockchainSQL.Server {
	/// <summary>The Web Database step, injected when the web explorer is enabled: the web explorer's own database, which this step can generate.</summary>
	public partial class WebDatabaseScreen : InstallWizardScreenBase {
		public WebDatabaseScreen() {
			InitializeComponent();
		}

		public override async Task<Result> Validate() {
			var result = Result.Default;
			var webResult = await _webDatabaseConnectionPanel.TestConnection();
			if (webResult.IsFailure) {
				result.AddError("Unable to connect to web database");
				result.Merge(webResult);
			}
			return result;
		}

		public override Task OnNext() {
			CopyUIToModel();
			return Task.CompletedTask;
		}

		protected override void CopyModelToUI() {
			if (Wizard == null)
				return;
			_webDatabaseConnectionPanel.SelectedDBMSType = Model.WebSettings.WebDBMSType;
			_webDatabaseConnectionPanel.ConnectionString = Model.WebSettings.WebDatabaseConnectionString;
		}

		protected override void CopyUIToModel() {
			Model.WebSettings.WebDBMSType = _webDatabaseConnectionPanel.SelectedDBMSType;
			Model.WebSettings.WebDatabaseConnectionString = _webDatabaseConnectionPanel.ConnectionString;
		}

		private async Task<Result> TestWebDatabaseConnection() {
			var result = Result.Default;
			try {
				this.EnableChildren(false);
				_loadingCircle.Enabled = true;
				_loadingCircle.Active = true;
				result = await _webDatabaseConnectionPanel.TestConnection();
			} finally {
				this.EnableChildren(true);
				_loadingCircle.Active = false;
			}
			return result;
		}

		private async Task<bool> GenerateWebDatabase(DatabaseGenerationDataPolicy dataPolicy, DBMSType dbmsType, string connectionString, string databaseName) {
			using (_loadingCircle.BeginAnimationScope()) {
				var dropExisting = false;
				var createShell = false;
				var createDatabase = false;
				var schemaGenerator = WebDatabase.NewDatabaseGenerator(dbmsType);
				if (await Task.Run(() => schemaGenerator.DatabaseExists(connectionString))) {
					switch (
						await QuestionDialog.ShowAsync(
							this,
							SystemIconType.Warning,
							"Database Already Exists",
							"Database already exists. What would you like to do?",
							"&Cancel", "&Overwrite", "&Append")
						) {
						case DialogExResult.Button1:
							return false;
						case DialogExResult.Button2:
							dropExisting = true;
							createShell = true;
							createDatabase = true;
							break;
						case DialogExResult.Button3:
							createDatabase = true;
							break;
					}
				} else {
					createShell = true;
					createDatabase = true;
				}

				if (dropExisting)
					await Task.Run(() => schemaGenerator.DropDatabase(connectionString));

				if (createShell)
					await Task.Run(() => schemaGenerator.CreateEmptyDatabase(connectionString));

				if (createDatabase)
					await Task.Run(() => schemaGenerator.CreateApplicationDatabase(connectionString, dataPolicy, databaseName));

				await DialogEx.ShowAsync(this, "Success", "Database Created", MessageBoxButtons.OK, MessageBoxIcon.Information);

				return true;
			}
		}

		private async void GenerateWebDatabaseButton_Click(object sender, EventArgs e) {
			try {
				using (_loadingCircle.BeginAnimationScope(this)) {
					var dbmsType = _webDatabaseConnectionPanel.SelectedDBMSType;
					var connectionString = _webDatabaseConnectionPanel.ConnectionString;
					var databaseName = _webDatabaseConnectionPanel.DatabaseName;
					await GenerateWebDatabase(DatabaseGenerationDataPolicy.PrimingData, dbmsType, connectionString, databaseName);
				}
			} catch (Exception error) {
				await ExceptionDialog.ShowAsync(this, error);
			}
		}

		private async void TestWebDatabaseButton_Click(object sender, EventArgs e) {
			try {
				Result testResult;
				using (_loadingCircle.BeginAnimationScope(this)) {
					testResult = await TestWebDatabaseConnection();
				}
				if (testResult.IsFailure)
					await DialogEx.ShowAsync(this, testResult.ErrorMessages.ToParagraphCase(), "Connection Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
				else
					await DialogEx.ShowAsync(this, "Success", "Connection Succeeded", MessageBoxButtons.OK, MessageBoxIcon.Information);
			} catch (Exception error) {
				await ExceptionDialog.ShowAsync(this, error);
			}
		}
	}
}
