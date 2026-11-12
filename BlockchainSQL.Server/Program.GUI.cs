// Copyright (c) Herman Schoenfeld 2018 - Present. All rights reserved. (https://sphere10.com/products/blockchainsql)
// Author: Herman Schoenfeld <herman@sphere10.com>
//
// Distributed under the GPLv3 software license, see the accompanying file LICENSE 
// or visit https://github.com/HermanSchoenfeld/blockchainsql/blob/master/LICENSE
//
// This notice must not be removed when duplicating this file or its contents, in whole or in part.

using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.ServiceProcess;
using System.Windows.Forms;
using BlockchainSQL.Processing;
using Sphere10.Framework;
using Sphere10.Framework.Data;
using Sphere10.Framework.Windows.Forms;
using Sphere10.Framework.Application;

namespace BlockchainSQL.Server {
	public static partial class Program {

		public static void RunAsGUI() {
			System.Windows.Forms.Application.EnableVisualStyles();
			System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(false);
			AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
			System.Windows.Forms.Application.ThreadException += async (s, e) => {
				await Tools.Exceptions.ExecuteCapturingExceptionAsync(() => ExceptionDialog.ShowAsync(null, "Error", e.Exception));
			};
			SystemLog.RegisterLogger(new ConsoleLogger());
			BuildFramework()
				.AddModule<Sphere10.Framework.Windows.Forms.ModuleConfiguration>()
				.AddModule<Sphere10.Framework.Windows.Forms.MSSQL.ModuleConfiguration>()
				.AddModule<Sphere10.Framework.Windows.Forms.Sqlite.ModuleConfiguration>()
				.UseMainForm<BSQLMainForm>()
				.StartWinFormsApplication();
		}

		static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e) {
			try {
				if (e.ExceptionObject is Exception exception) {
					// A terminating process callback is synchronous and cannot await a managed dialog.
					MessageBox.Show(exception.ToDisplayString(), "Unexpected error", MessageBoxButtons.OK, MessageBoxIcon.Error);
				} else MessageBox.Show("No information available", "Unexpected Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			} catch {
			}
		}
	}
}
