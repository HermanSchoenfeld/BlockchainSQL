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
	/// The Web Explorer step: whether the service hosts the web explorer, its HTTP port, and the name and password of its administrator.
	/// Enabling it injects the Web Database and Web Explorer Blockchain Database steps after this one; disabling it removes them again.
	/// </summary>
	/// <remarks>
	/// The web explorer ships without an administrator password, so a hosted explorer gets one here. Only its salted hash enters the model.
	/// </remarks>
	public partial class WebSettingsScreen : InstallWizardScreenBase {
		private const int DefaultPort = 5000;

		public WebSettingsScreen() {
			InitializeComponent();
		}

		public override Task<Result> Validate() {
			var proposed = new WebSettings { Enabled = _enableWebUICheckBox.Checked, Port = _portIntBox.Value.GetValueOrDefault(DefaultPort) };
			var result = proposed.Validate();

			// A hosted explorer needs an administrator, typed twice alike
			if (proposed.Enabled) {
				result.Merge(WebSettings.ValidateAdministrator(_adminNameTextBox.Text, _adminPasswordTextBox.Text));
				if (_adminPasswordTextBox.Text != _adminConfirmTextBox.Text)
					result.AddError("The two administrator passwords differ.");
			}
			return Task.FromResult(result);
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
			_adminNameTextBox.Text = Model.WebSettings.AdminUsername;

			// The password boxes keep what was typed. The model holds only the hash, which cannot be shown.
			ShowPortAvailability();
		}

		protected override void CopyUIToModel() {
			Model.WebSettings.Enabled = _enableWebUICheckBox.Checked;
			Model.WebSettings.Port = _portIntBox.Value.GetValueOrDefault(DefaultPort);

			// An explorer that is not hosted has no administrator. For a hosted one Validate has accepted the name and password before Next.
			if (!Model.WebSettings.Enabled) {
				Model.WebSettings.AdminUsername = string.Empty;
				Model.WebSettings.AdminPasswordHash = string.Empty;
			} else if (WebSettings.ValidateAdministrator(_adminNameTextBox.Text, _adminPasswordTextBox.Text).IsSuccess)
				Model.WebSettings.SetAdministrator(_adminNameTextBox.Text, _adminPasswordTextBox.Text);
		}

		private void EnableWebUICheckBox_CheckedChanged(object sender, EventArgs e) => ShowPortAvailability();

		// The port and the administrator apply only to a hosted explorer, so they are disabled with their labels and explanations otherwise.
		private void ShowPortAvailability() {
			var enabled = _enableWebUICheckBox.Checked;
			_portLabel.Enabled = enabled;
			_portIntBox.Enabled = enabled;
			_portExplanationLabel.Enabled = enabled;
			_adminNameLabel.Enabled = enabled;
			_adminNameTextBox.Enabled = enabled;
			_adminPasswordLabel.Enabled = enabled;
			_adminPasswordTextBox.Enabled = enabled;
			_adminConfirmLabel.Enabled = enabled;
			_adminConfirmTextBox.Enabled = enabled;
			_adminExplanationLabel.Enabled = enabled;
		}
	}
}
