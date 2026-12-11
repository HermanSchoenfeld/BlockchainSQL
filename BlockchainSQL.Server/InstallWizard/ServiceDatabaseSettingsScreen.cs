// Copyright (c) Herman Schoenfeld 2018 - Present. All rights reserved. (https://sphere10.com/products/blockchainsql)
// Author: Herman Schoenfeld <herman@sphere10.com>
//
// Distributed under the GPLv3 software license, see the accompanying file LICENSE
// or visit https://github.com/HermanSchoenfeld/blockchainsql/blob/master/LICENSE
//
// This notice must not be removed when duplicating this file or its contents, in whole or in part.

using Sphere10.Framework;
using System.Threading.Tasks;
using BlockchainSQL.DataAccess;
using BlockchainSQL.Processing;

namespace BlockchainSQL.Server {
	/// <summary>The Blockchain Database step: the database the service indexes the blockchain into, which the web explorer also reads by default.</summary>
	public partial class ServiceDatabaseSettingsScreen : InstallWizardScreenBase {
		public ServiceDatabaseSettingsScreen() {
			InitializeComponent();
		}

		public override Task<Result> Validate() => ValidateDatabase();

		public async Task<Result> ValidateDatabase() {
			var result = await _blockchainDatabaseSettingsControl.DatabasePanel.TestConnection();
			if (result.IsSuccess) {
				var dac = BlockchainDatabase.NewDAC(_blockchainDatabaseSettingsControl.DatabasePanel.GetDAC());
				if (!dac.IsValidSchema())
					result.AddError("BlockchainSQL Database schema is not valid. Try regenerating.");
			}
			return result;
		}

		public override Task OnNext() {
			CopyUIToModel();
			// The web explorer reads the same blockchain database unless its own step changes it.
			Model.WebSettings.BlockchainDBMSType = Model.ServiceDatabaseSettings.DBMSType;
			Model.WebSettings.BlockchainDatabaseConnectionString = Model.ServiceDatabaseSettings.ConnectionString;
			return Task.CompletedTask;
		}

		protected override void CopyModelToUI() {
			if (Wizard == null)
				return;
			_blockchainDatabaseSettingsControl.Model = new ServiceDatabaseSettings {
				DBMSType = Model.ServiceDatabaseSettings.DBMSType,
				ConnectionString = Model.ServiceDatabaseSettings.ConnectionString,
			};
		}

		// The panel holds the accepted connection, whether or not its edits have reached the settings control's model yet.
		protected override void CopyUIToModel() {
			Model.ServiceDatabaseSettings.DBMSType = _blockchainDatabaseSettingsControl.DatabasePanel.SelectedDBMSType;
			Model.ServiceDatabaseSettings.ConnectionString = _blockchainDatabaseSettingsControl.DatabasePanel.ConnectionString;
		}

	}
}
