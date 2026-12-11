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
	/// <summary>The Trusted Node step: the Bitcoin node the service reads blocks from, and how often it polls it.</summary>
	public partial class ServiceNodeSettingsScreen : InstallWizardScreenBase {
		public ServiceNodeSettingsScreen() {
			InitializeComponent();
		}

		// The settings control edits its own copy of the node settings, which the wizard's model receives in OnNext.
		public override Task<Result> Validate() => Task.FromResult(_nodeSettingsControl.Model.Validate());

		public override Task OnNext() {
			CopyUIToModel();
			return Task.CompletedTask;
		}

		protected override void CopyModelToUI() {
			if (Wizard == null)
				return;
			_nodeSettingsControl.Model = new ServiceNodeSettings {
				IP = Model.NodeSettings.IP,
				Port = Model.NodeSettings.Port,
				PollRateSEC = Model.NodeSettings.PollRateSEC
			};
		}

		protected override void CopyUIToModel() {
			Model.NodeSettings.IP = _nodeSettingsControl.Model.IP;
			Model.NodeSettings.Port = _nodeSettingsControl.Model.Port;
			Model.NodeSettings.PollRateSEC = _nodeSettingsControl.Model.PollRateSEC;
		}
	}
}
