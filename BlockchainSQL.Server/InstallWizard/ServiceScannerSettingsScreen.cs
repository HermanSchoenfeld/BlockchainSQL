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
	/// <summary>The Scanner step: whether the scanner stores script instructions, and the memory its processing buffers may use.</summary>
	public partial class ServiceScannerSettingsScreen : InstallWizardScreenBase {
		public ServiceScannerSettingsScreen() {
			InitializeComponent();
		}

		// The settings control edits its own copy of the scanner settings, which the wizard's model receives in OnNext.
		public override Task<Result> Validate() => Task.FromResult(_scannerSettingsControl.Model.Validate());

		public override Task OnNext() {
			CopyUIToModel();
			return Task.CompletedTask;
		}

		protected override void CopyModelToUI() {
			if (Wizard == null)
				return;
			_scannerSettingsControl.Model = new ServiceScannerSettings {
				StoreScriptData = Model.ScannerSettings.StoreScriptData,
				MaxMemoryBufferSizeMB = Model.ScannerSettings.MaxMemoryBufferSizeMB
			};
		}

		protected override void CopyUIToModel() {
			Model.ScannerSettings.StoreScriptData = _scannerSettingsControl.Model.StoreScriptData;
			Model.ScannerSettings.MaxMemoryBufferSizeMB = _scannerSettingsControl.Model.MaxMemoryBufferSizeMB;
		}

	}
}
