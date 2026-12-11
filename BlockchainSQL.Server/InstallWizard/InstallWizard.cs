// Copyright (c) Herman Schoenfeld 2018 - Present. All rights reserved. (https://sphere10.com/products/blockchainsql)
// Author: Herman Schoenfeld <herman@sphere10.com>
//
// Distributed under the GPLv3 software license, see the accompanying file LICENSE 
// or visit https://github.com/HermanSchoenfeld/blockchainsql/blob/master/LICENSE
//
// This notice must not be removed when duplicating this file or its contents, in whole or in part.

using Sphere10.Framework;
using Sphere10.Framework.Windows.Forms;
using System;
using System.Collections.Generic;

using System.Threading.Tasks;

namespace BlockchainSQL.Server;

/// <summary>
/// Installs the BlockchainSQL Windows Service: Installation Directory, Blockchain Database, Trusted Node, Scanner and Web Explorer steps, then the
/// Web Database and Web Explorer Blockchain Database steps when the web explorer is enabled, and a review finished by Install. Each step is
/// shown at its own height.
/// </summary>
public class InstallWizard : WinFormsWizardBase<InstallWizardModel> {

	public InstallWizard()
		: base("Install BlockchainSQL Server Service", InstallWizardModel.Default, "Install") {
		StepSizing = WizardStepSizing.EachStep;
	}

	protected override Task<Result> Validate() {
		// Rely on screen validations
		return Task.FromResult(Result.Default);
	}

	protected override async Task<Result> Finish() {
		try {
			await ServiceManager.LaunchInstallServiceProcess(Model.ServiceDirectory,
				Model.StartAfterInstall,
				Model.ServiceDatabaseSettings,
				Model.NodeSettings,
				Model.ScannerSettings,
				Model.WebSettings);
		} catch (Exception error) {
			return Result.Error("Failed to install Service Process.", error.ToDisplayString());
		}
		return Result.Success;
	}

	protected override IEnumerable<WinFormsWizardScreen<InstallWizardModel>> ConstructScreens() {
		yield return new InstallationDirectoryScreen();
		yield return new ServiceDatabaseSettingsScreen();
		yield return new ServiceNodeSettingsScreen();
		yield return new ServiceScannerSettingsScreen();
		yield return new WebSettingsScreen();
		yield return new InstallReviewScreen();
	}

}
