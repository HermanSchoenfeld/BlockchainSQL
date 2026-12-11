// Copyright (c) Herman Schoenfeld 2018 - Present. All rights reserved. (https://sphere10.com/products/blockchainsql)
// Author: Herman Schoenfeld <herman@sphere10.com>
//
// Distributed under the GPLv3 software license, see the accompanying file LICENSE
// or visit https://github.com/HermanSchoenfeld/blockchainsql/blob/master/LICENSE
//
// This notice must not be removed when duplicating this file or its contents, in whole or in part.

using BlockchainSQL.Processing;
using Sphere10.Framework;
using System.Threading.Tasks;

namespace BlockchainSQL.Server {
	/// <summary>
	/// The Web Explorer Blockchain Database step, injected when the web explorer is enabled: the blockchain database the explorer reads, which the
	/// Blockchain Database step fills in.
	/// </summary>
	public partial class WebBlockchainDatabaseScreen : InstallWizardScreenBase {
		public WebBlockchainDatabaseScreen() {
			InitializeComponent();
		}

		public override async Task<Result> Validate() {
			var result = Result.Default;
			var bsqlResult = await _blockchainDatabaseSettingsControl.DatabasePanel.TestConnection();
			if (bsqlResult.IsFailure) {
				result.AddError("Unable to connect to blockchain database");
				result.Merge(bsqlResult);
			}
			return result;
		}

		public override Task OnNext() {
			CopyUIToModel();
			return Task.CompletedTask;
		}

		// The settings control edits a copy of the explorer's blockchain connection.
		protected override void CopyModelToUI() {
			if (Wizard == null)
				return;
			_blockchainDatabaseSettingsControl.Model = new ServiceDatabaseSettings {
				DBMSType = Model.WebSettings.BlockchainDBMSType,
				ConnectionString = Model.WebSettings.BlockchainDatabaseConnectionString,
			};
		}

		protected override void CopyUIToModel() {
			Model.WebSettings.BlockchainDBMSType = _blockchainDatabaseSettingsControl.DatabasePanel.SelectedDBMSType;
			Model.WebSettings.BlockchainDatabaseConnectionString = _blockchainDatabaseSettingsControl.DatabasePanel.ConnectionString;
		}
	}
}
