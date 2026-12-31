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
using System.Reflection;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;
using BlockchainSQL.Processing;
using Sphere10.Framework;
using Sphere10.Framework.Application;
using Sphere10.Framework.Data;

namespace BlockchainSQL.Server {

	public class ServiceManager {
		
		public const string ServiceName = "BlockchainSQL Server";

		/// <summary>
		/// Launches the service installation.
		/// </summary>
		/// <param name="destPath">Path service will be installed to</param>
		/// <param name="startAfterInstall">Whether to launch service after installation</param>
		/// <returns>Task</returns>
		/// <remarks>Settings are shared between web/service/gui and should be set before installation of service.</remarks>
		public static async Task LaunchInstallServiceProcess(string destPath, bool startAfterInstall, ServiceDatabaseSettings dbSettings, ServiceNodeSettings nodeSettings, ServiceScannerSettings scannerSettings, WebSettings webSettings) {
			var args = new StringBuilder();
			args.Append($"install --path \"{destPath}\" --dbms {dbSettings.DBMSType} --db {Tools.Runtime.EncodeCommandLineArgumentWin(dbSettings.ConnectionString)} --ip {nodeSettings.IP} --port {nodeSettings.Port} --poll {nodeSettings.PollRateSEC} --maxmem {scannerSettings.MaxMemoryBufferSizeMB}");
			if (scannerSettings.StoreScriptData)
				args.Append(" --store_scripts");
			if (startAfterInstall)
				args.Append(" --start");
			if (webSettings.Enabled) {
				args.Append($" --web --web_port {webSettings.Port} --web_dbms {webSettings.WebDBMSType} --web_db {Tools.Runtime.EncodeCommandLineArgumentWin(webSettings.WebDatabaseConnectionString)} --web_bsql_dbms {webSettings.BlockchainDBMSType} --web_bsql_db {Tools.Runtime.EncodeCommandLineArgumentWin(webSettings.BlockchainDatabaseConnectionString)}");

				// The administrator travels as a name and a password hash. A command line can be read by other programs, so it carries no password.
				if (webSettings.HasAdministrator)
					args.Append($" --web_admin {Tools.Runtime.EncodeCommandLineArgumentWin(webSettings.AdminUsername)} --web_admin_hash {webSettings.AdminPasswordHash}");
			}

			var location = Tools.Runtime.GetExecutablePath();
			var fileName = location.EndsWith(".dll")
				? location.TrimEnd(".dll") + ".exe"
				: location;
			
			var info = new ProcessStartInfo {
				FileName = fileName,
				Arguments = args.ToString(), 
				ErrorDialog = false,
				UseShellExecute = false,
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				Verb = "runas",
			};
			var started = Process.Start(info);

			await started.WaitForExitAsync();
			if (started.ExitCode != 0) {
				//if (Directory.Exists(destPath)) // DO NOT DELETE SINCE INSTALLING TWICE WILL REMOVE FILES BUT KEEP SERVICE
				//    await FileSystem.DeleteAllFilesAsync(destPath, true, true); // cleans up locked files
				var output = await started.StandardOutput.ReadToEndAsync();
				throw new SoftwareException(!string.IsNullOrWhiteSpace(output) ? output : "Error during service install.");
			}
		}

		/// <summary>
		/// Checks that the service can be installed into a folder: no service is installed yet, and the folder is new or empty. The folder
		/// becomes the service's own, which an uninstall deletes, so it must not hold anything else.
		/// </summary>
		/// <remarks>
		/// Until version 1.2 a folder with files failed the installation, and the failure then deleted the folder with everything in it.
		/// A folder with only sub-folders was accepted and deleted in the same way when a later step failed.
		/// </remarks>
		public static Result ValidateInstallDirectory(string destPath) {
			var result = Result.Default;

			// A second installation would fail after its files were copied, and its clean-up would delete the first one's program
			if (IsInstalled())
				result.AddError(
					"The {0} service is already installed in '{1}'. Uninstall it first.",
					ServiceName,
					Path.GetDirectoryName(GetInstalledServiceExecutablePath())
				);

			// Nothing that lies in the folder already may become part of the installation
			if (!Tools.FileSystem.IsWellFormedDirectoryPath(destPath))
				result.AddError("Malformed destination path '{0}'", destPath);
			else if (Directory.Exists(destPath) && Directory.EnumerateFileSystemEntries(destPath).Any())
				result.AddError("Folder '{0}' is not empty. Choose an empty folder or a new one. Nothing in it was changed.", destPath);
			return result;
		}

		/// <summary>Copies the running program into an empty or new folder and registers it as the Windows service.</summary>
		public static async Task InstallService(string destPath, bool startAfterInstall) {
			// A refusal comes before anything is copied, so it never reaches the clean-up below
			var validation = ValidateInstallDirectory(destPath);
			if (validation.IsFailure)
				throw new SoftwareException(validation);

			// The program that runs is the one that gets installed
			var location = Assembly.GetExecutingAssembly().Location;
			var currentExePath = location.EndsWith(".dll")
				? location.TrimEnd(".dll") + ".exe"
				: location;

			var registered = false;
			try {
				Tools.FileSystem.CopyDirectory(Path.GetDirectoryName(currentExePath), destPath, true);

				var destExePath = Path.Combine(destPath, Path.GetFileName(currentExePath));
				Debug.Assert(File.Exists(destExePath));

				await RunServiceControl("Error during service install.", GetCreateServiceArguments(destExePath));
				registered = true;

				if (startAfterInstall) {
					var serviceController = GetServiceController();
					serviceController?.Start();
				}
			} catch {
				// A service whose program is deleted below must not stay registered. Until version 1.2 it did, when its start failed.
				if (registered)
					await RemoveServiceRegistrationQuietly();

				// The folder was empty or new, so everything in it now is the installer's own
				if (Directory.Exists(destPath))
					await Task.Run(() => Tools.FileSystem.DeleteDirectory(destPath, true));
				throw;
			}
		}

		/// <summary>The arguments that register a program as the service with the Service Control Manager's command.</summary>
		/// <remarks>
		/// The path is registered inside quotation marks. Until version 1.2 it was registered without them. For a path with a space
		/// Windows then tries each shorter name first, so a program placed at such a name would have run as the service.
		/// </remarks>
		public static string[] GetCreateServiceArguments(string executablePath) {
			Guard.ArgumentNotNullOrEmpty(executablePath, nameof(executablePath));
			return new[] { "create", ServiceName, "binPath=", $"\"{executablePath}\"", "start=", "auto" };
		}

		private static async Task RunServiceControl(string failureMessage, params string[] arguments) {
			var info = new ProcessStartInfo {
				FileName = "sc.exe",
				Verb = "runas",
				ErrorDialog = false,
				UseShellExecute = false,
				RedirectStandardOutput = true,
				RedirectStandardError = true
			};
			foreach (var argument in arguments)
				info.ArgumentList.Add(argument);

			var started = Process.Start(info);
			await started.WaitForExitAsync();
			if (started.ExitCode != 0) {
				var output = await started.StandardOutput.ReadToEndAsync();
				throw new SoftwareException(!string.IsNullOrWhiteSpace(output) ? output : failureMessage);
			}
		}

		// The failure that is being handled is the one to report, so a second failure here is left in the log only
		private static async Task RemoveServiceRegistrationQuietly() {
			try {
				await RunServiceControl("Error during service uninstall.", "delete", ServiceName);
			} catch (Exception error) {
				SystemLog.Exception(error);
			}
		}

		/// <summary>
		/// Checks that a folder is the one the installed service runs from. It is the only folder an uninstall may delete, and the only
		/// one whose program an uninstall may start.
		/// </summary>
		/// <remarks>
		/// Until version 1.2 the folder that the user selected was taken as it was: its only program was started with administrator
		/// rights, and the folder was deleted, without a comparison with the service's registration.
		/// </remarks>
		public static Result ValidateUninstallDirectory(string destPath) {
			var result = Result.Default;

			// Without a service there is no folder that belongs to it
			if (!IsInstalled()) {
				result.AddError("The {0} service is not installed, so no folder is removed.", ServiceName);
				return result;
			}

			// The folder must be the registered one, whatever its spelling
			var serviceDirectory = Path.GetDirectoryName(GetInstalledServiceExecutablePath());
			var selectedDirectory = Path.TrimEndingDirectorySeparator(Path.GetFullPath(destPath));
			if (!string.Equals(selectedDirectory, Path.TrimEndingDirectorySeparator(serviceDirectory), StringComparison.OrdinalIgnoreCase))
				result.AddError("The {0} service is installed in '{1}', not in '{2}'. Nothing was changed.", ServiceName, serviceDirectory, destPath);
			return result;
		}

		public static async Task LaunchUninstallServiceProcess(string destPath) {
			Guard.ArgumentNotNullOrEmpty(destPath, nameof(destPath));
			if (String.IsNullOrWhiteSpace(destPath))
				throw new ArgumentNullException("destPath", destPath);

			// Only the service's own folder is accepted, before any program is started
			var validation = ValidateUninstallDirectory(destPath);
			if (validation.IsFailure)
				throw new SoftwareException(validation);

			// The program that is started is the one Windows runs as the service, never another one that lies in a folder
			var executablePath = GetInstalledServiceExecutablePath();
			if (!File.Exists(executablePath))
				throw new SoftwareException("Service executable not found at '{0}'", destPath);

			var info = new ProcessStartInfo {
				UseShellExecute = false,
				FileName = executablePath,
				Arguments = String.Format("uninstall --path \"{0}\"", destPath),
				ErrorDialog = false,
				Verb = "runas",
				RedirectStandardOutput = true,
			};
			var started = Process.Start(info);
		
			await started.WaitForExitAsync();
			
			if (started.ExitCode != 0) {
				throw new SoftwareException(await started.StandardOutput.ReadToEndAsync());
			}
			// Clean dangling files left due to file lock bugs from ManagedInstallerClass
			await Task.Run(() => Tools.FileSystem.DeleteDirectory(destPath));
		}

		public static async Task UninstallService(string destPath) {
			if (string.IsNullOrWhiteSpace(destPath))
				throw new ArgumentNullException(nameof(destPath), destPath);

			// Only the service's own folder is accepted, before the service is stopped or anything is deleted
			var validation = ValidateUninstallDirectory(destPath);
			if (validation.IsFailure)
				throw new SoftwareException(validation);

			var serviceController = GetServiceController();
			if (serviceController != null) {
				if (serviceController.CanStop) {
					serviceController.Stop();
					serviceController.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(30));
				}
			}

			if (!Directory.Exists(destPath))
				throw new ArgumentException("Service is not installed at '{0}'".FormatWith(destPath), nameof(destPath));

			var files = Directory.GetFiles(destPath, "*.exe").Where(f => !f.ToUpperInvariant().EndsWith(".VSHOST.EXE")).ToArray();
			if (files.Length == 0) {
				throw new SoftwareException("Service executable not found at '{0}'", destPath);
			}

			if (files.Length != 1) {
				throw new SoftwareException("Conflicting executables found at '{0}'. Remove foreign files ending with '-Service.exe'.", destPath);
			}

			await RunServiceControl("Error during service uninstall.", "delete", ServiceName);

			GlobalSettings.Get<ServiceDatabaseSettings>().Delete();
			GlobalSettings.Get<ServiceNodeSettings>().Delete();
			GlobalSettings.Get<ServiceScannerSettings>().Delete();
			GlobalSettings.Get<WebSettings>().Delete();

			await Task.Run(() => Tools.FileSystem.DeleteDirectory(destPath, true));
		}

		public static async Task SetServiceRecovery(TimeSpan duration) {
			var info = new ProcessStartInfo("cmd.exe", string.Format("/c sc failure \"{1}\" reset=0 actions=restart/{0}/restart/{0}/restart/{0}", duration.Milliseconds, ServiceName));
			var process = Process.Start(info);
			await process.WaitForExitAsync();
		}

		public static ServiceController GetServiceController() {
			return ServiceController
					.GetServices()
					.FirstOrDefault(s => s.ServiceName == ServiceName);
		}

		public static bool IsInstalled() => ServiceController.GetServices().Any(s => s.ServiceName == ServiceName);

		/// <summary>The full path of the program that Windows runs as the installed service. The service must be installed.</summary>
		public static string GetInstalledServiceExecutablePath() {
			// Installations up to version 1.2 registered the path without quotation marks and without arguments, so the whole text is the path
			var binaryPath = Tools.Windows.Services.ReadConfiguration(ServiceName).BinaryPath.Trim();
			return Path.GetFullPath(binaryPath.StartsWith('"') ? Tools.Windows.Services.ResolveExecutablePath(binaryPath) : binaryPath);
		}
		
	}
}
