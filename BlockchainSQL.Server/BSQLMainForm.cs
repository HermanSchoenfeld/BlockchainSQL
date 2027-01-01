// Copyright (c) Herman Schoenfeld 2018 - Present. All rights reserved. (https://sphere10.com/products/blockchainsql)
// Author: Herman Schoenfeld <herman@sphere10.com>
//
// Distributed under the GPLv3 software license, see the accompanying file LICENSE 
// or visit https://github.com/HermanSchoenfeld/blockchainsql/blob/master/LICENSE
//
// This notice must not be removed when duplicating this file or its contents, in whole or in part.

using Sphere10.Framework.Windows.Forms;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Sphere10.Framework.Application;
using Sphere10.Framework.Application.UI;
using BlockchainSQL.Processing;
using Microsoft.Extensions.DependencyInjection;

namespace BlockchainSQL.Server {
	public partial class BSQLMainForm : MainForm {
		public BSQLMainForm() {
			InitializeComponent();
			// The manuals head the Help menu that every application window has
			ToolStripItem[] manuals = [_productManualMenuItem, _hardwareManualMenuItem, _manualSeparator];
			for (var index = 0; index < manuals.Length; index++)
				HelpToolStripMenuItem.DropDownItems.Insert(index, manuals[index]);
			base.MenuStrip.Visible = true;
			base.ToolStrip.Visible = false;
			base.StatusStrip.Visible = false;
		}

		protected override void OnLoad(EventArgs e) {
			base.OnLoad(e);
			// This program has no application screens, so the menus that list them and set their options have nothing to offer
			ScreensToolStripMenuItem.Available = false;
			OptionsToolStripMenuItem.Available = false;
		}

		protected override void OnActivated(EventArgs e) {
			base.OnActivated(e);
			_installServiceButton.Enabled = !ServiceManager.IsInstalled();
			_uninstallServiceButton.Enabled = !_installServiceButton.Enabled;
			//_databaseDiagnosticButton.Enabled = _uninstallServiceButton.Enabled;
		}

		protected override Task<bool> ConfirmExitAsync() {
			// The management window previously closed immediately; retain that policy with the current runner's shutdown lifecycle.
			return Task.FromResult(true);
		}

		private async void _generateDatabaseButton_Click(object sender, EventArgs e) {
			await OpenForm<GenerateDatabaseForm>();
		}

		private async void _blockFileScannerButton_Click(object sender, EventArgs e) {
			await OpenForm<BlockFileImporterForm>();
		}

		private async void _installServiceButton_Click(object sender, EventArgs e) {
			try {
				using var wizard = new InstallWizard();
				if (await wizard.Start(this) == WizardResult.Success)
					await DialogEx.ShowAsync(this, "BlockchainSQL Server Windows Service was installed", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
			} catch (Exception error) {
				await ExceptionDialog.ShowAsync(this, error);
			}
		}

		private async void _uninstallServiceButton_Click(object sender, EventArgs e) {
			try {
				using var dirPicker = new FolderBrowserDialog();
				dirPicker.Description = "Select folder where BlockchainSQL Service is installed";
				dirPicker.ShowNewFolderButton = false;
				if (dirPicker.ShowDialog(this) == DialogResult.OK) {
					var dir = dirPicker.SelectedPath;
					using (LoadingCircle.EnterAnimationScope(this)) {
						await ServiceManager.LaunchUninstallServiceProcess(dir);
					}
					await DialogEx.ShowAsync(this, "BlockchainSQL Server Windows Service was uninstalled", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
				}
			} catch (Exception error) {
				await ExceptionDialog.ShowAsync(this, error);
			}
		}

		private async void _networkButton_Click(object sender, EventArgs e) {
			await OpenForm<NetworkBlockImporterForm>();
		}

		private async void _databaseDiagnosticButton_Click(object sender, EventArgs e) {
			await OpenForm<DiagnosticForm>();
		}

		private async void _productManualMenuItem_Click(object sender, EventArgs e) {
			try {
				var launcher = Sphere10Framework.Instance.ServiceProvider.GetService<IWebsiteLauncher>();
				await launcher.LaunchWebsiteAsync("https://sphere10.com/products/blockchainsql/manual");
			} catch (Exception error) {
				await ExceptionDialog.ShowAsync(this, error);
			}
		}

		private async void _hardwareManualMenuItem_Click(object sender, EventArgs e) {
			try {
				var launcher = Sphere10Framework.Instance.ServiceProvider.GetService<IWebsiteLauncher>();
				await launcher.LaunchWebsiteAsync("https://sphere10.com/products/blockchainsql/hardware-guide");
			} catch (Exception error) {
				await ExceptionDialog.ShowAsync(this, error);
			}
		}

		private async Task OpenForm<TForm>()
			where TForm : Form, new() {
			try {
				using var form = new TForm();
				await form.ShowDialogAsync(this);
			} catch (Exception error) {
				await ExceptionDialog.ShowAsync(this, error);
			}
		}

	}
}
