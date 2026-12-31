// Copyright (c) Herman Schoenfeld 2018 - Present. All rights reserved. (https://sphere10.com/products/blockchainsql)
// Author: Herman Schoenfeld <herman@sphere10.com>
//
// Distributed under the GPLv3 software license, see the accompanying file LICENSE
// or visit https://github.com/HermanSchoenfeld/blockchainsql/blob/master/LICENSE
//
// This notice must not be removed when duplicating this file or its contents, in whole or in part.

using Sphere10.Framework;
using Sphere10.Framework.Windows.Forms;
using System.IO;
using System.Threading.Tasks;

namespace BlockchainSQL.Server {
	/// <summary>The Installation Directory step: the folder the service is installed in, optionally in its own sub-folder.</summary>
	public partial class InstallationDirectoryScreen : InstallWizardScreenBase {
		private const string DefaultBlockchainSQLServiceFolder = "BlockchainSQL";

		public InstallationDirectoryScreen() {
			InitializeComponent();
			StateChanged += TryShowInstallDir;
			_createServiceFolderCheckBox.Text = string.Format(_createServiceFolderCheckBox.Text, DefaultBlockchainSQLServiceFolder);
		}

		// The directory the service installs to, as the step's inputs name it.
		private string SelectedDirectory {
			get {
				var dir = _pathSelector.Path;
				if (_createServiceFolderCheckBox.Checked && !string.IsNullOrWhiteSpace(dir))
					dir = Path.Combine(dir, DefaultBlockchainSQLServiceFolder);
				return dir;
			}
		}

		/// <summary>Accepts a new or empty folder. A folder that holds anything is refused, because the installation never deletes what it finds.</summary>
		public override Task<Result> Validate() => Task.FromResult(ServiceManager.ValidateInstallDirectory(SelectedDirectory));

		public override Task OnNext() {
			CopyUIToModel();
			return Task.CompletedTask;
		}

		protected override void CopyUIToModel() => Model.ServiceDirectory = SelectedDirectory;

		protected override void CopyModelToUI() {
			if (Wizard == null)
				return;
			if (string.IsNullOrWhiteSpace(Model.ServiceDirectory)) {
				_pathSelector.Path = string.Empty;
				_createServiceFolderCheckBox.Checked = true;
				TryShowInstallDir();
				return;
			}

			var dir = Model.ServiceDirectory;
			if (dir.EndsWith(DefaultBlockchainSQLServiceFolder)) {
				dir = Tools.FileSystem.GetParentDirectoryPath(dir);
				_createServiceFolderCheckBox.Checked = true;
			} else
				_createServiceFolderCheckBox.Checked = false;
			_pathSelector.Path = dir;
			TryShowInstallDir();
		}

		// Names the folder the service will be installed in, as the inputs change.
		private void TryShowInstallDir() {
			var dir = SelectedDirectory;
			_installDirLabel.Text = !string.IsNullOrWhiteSpace(dir) && Path.IsPathFullyQualified(dir)
				? $"Installs to {dir}"
				: "Choose the folder to install the service in.";
		}
	}
}
