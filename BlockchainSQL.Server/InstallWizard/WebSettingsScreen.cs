// Copyright (c) Herman Schoenfeld 2018 - Present. All rights reserved. (https://sphere10.com/products/blockchainsql)
// Author: Herman Schoenfeld <herman@sphere10.com>
//
// Distributed under the GPLv3 software license, see the accompanying file LICENSE
// or visit https://github.com/HermanSchoenfeld/blockchainsql/blob/master/LICENSE
//
// This notice must not be removed when duplicating this file or its contents, in whole or in part.

using BlockchainSQL.Processing;
using Sphere10.Framework;
using System;
using System.Threading.Tasks;

namespace BlockchainSQL.Server {
	/// <summary>
	/// The Web Explorer step: whether the service hosts the web explorer, and its HTTP port. Enabling it injects the Web Database and Web Explorer
	/// Blockchain Database steps after this one; disabling it removes them again.
	/// </summary>
	public partial class WebSettingsScreen : InstallWizardScreenBase {
		private const int DefaultPort = 5000;

		public WebSettingsScreen() {
			InitializeComponent();
		}

		public override Task<Result> Validate() {
			var proposed = new WebSettings { Enabled = _enableWebUICheckBox.Checked, Port = _portIntBox.Value.GetValueOrDefault(DefaultPort) };
			return Task.FromResult(proposed.Validate());
		}

		public override async Task OnNext() {
			CopyUIToModel();
			Wizard.RemoveSubsequentScreensOfType<WebDatabaseScreen>();
			Wizard.RemoveSubsequentScreensOfType<WebBlockchainDatabaseScreen>();
			if (Model.WebSettings.Enabled) {
				// Inject inserts immediately after this step, so insert the later step first.
				await Wizard.InjectScreen(new WebBlockchainDatabaseScreen());
				await Wizard.InjectScreen(new WebDatabaseScreen());
			}
		}

		protected override void CopyModelToUI() {
			if (Wizard == null)
				return;
			_enableWebUICheckBox.Checked = Model.WebSettings.Enabled;
			_portIntBox.Value = Model.WebSettings.Port;
			ShowPortAvailability();
		}

		protected override void CopyUIToModel() {
			Model.WebSettings.Enabled = _enableWebUICheckBox.Checked;
			Model.WebSettings.Port = _portIntBox.Value.GetValueOrDefault(DefaultPort);
		}

		private void EnableWebUICheckBox_CheckedChanged(object sender, EventArgs e) => ShowPortAvailability();

		// The port applies only to a hosted explorer, so it is disabled with its label and explanation otherwise.
		private void ShowPortAvailability() {
			var enabled = _enableWebUICheckBox.Checked;
			_portLabel.Enabled = enabled;
			_portIntBox.Enabled = enabled;
			_portExplanationLabel.Enabled = enabled;
		}
	}
}
