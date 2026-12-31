// Copyright (c) Herman Schoenfeld 2018 - Present. All rights reserved. (https://sphere10.com/products/blockchainsql)
// Author: Herman Schoenfeld <herman@sphere10.com>
//
// Distributed under the GPLv3 software license, see the accompanying file LICENSE
// or visit https://github.com/HermanSchoenfeld/blockchainsql/blob/master/LICENSE
//
// This notice must not be removed when duplicating this file or its contents, in whole or in part.

using System;
using System.IO;
using BlockchainSQL.Server;
using NUnit.Framework;
using Sphere10.Framework;

namespace BlockchainSQL.NUnit {
	/// <summary>
	/// Checks that installing and uninstalling the Windows service never delete a folder that is not the service's own. Every case is one
	/// that the service manager refuses before it copies a file, starts a program or calls the Service Control Manager, so the tests
	/// work in a scratch folder and touch no service.
	/// </summary>
	[TestFixture]
	public class ServiceManagerTests {
		private string _folder;

		/// <summary>Creates the scratch folder of one test.</summary>
		[SetUp]
		public void CreateFolder() {
			// A new folder for each test, below the temporary folder
			_folder = Path.Combine(Path.GetTempPath(), "BlockchainSQL.Tests", Guid.NewGuid().ToString("N"));
			Directory.CreateDirectory(_folder);
		}

		/// <summary>Removes the scratch folder of one test.</summary>
		[TearDown]
		public void DeleteFolder() {
			// A test that failed may have removed the folder already
			if (Directory.Exists(_folder))
				Directory.Delete(_folder, true);
		}

		[Test]
		public void InstallingIntoAFolderWithFilesLeavesThemInPlace() {
			// A folder that holds somebody's file and sub-folder
			var file = Path.Combine(_folder, "keep.txt");
			var nestedFile = Path.Combine(_folder, "sub", "keep.txt");
			Directory.CreateDirectory(Path.GetDirectoryName(nestedFile));
			File.WriteAllText(file, "keep");
			File.WriteAllText(nestedFile, "keep");

			// The installation is refused and nothing is deleted
			Assert.That(async () => await ServiceManager.InstallService(_folder, false), Throws.InstanceOf<SoftwareException>());
			Assert.That(File.Exists(file), Is.True);
			Assert.That(File.Exists(nestedFile), Is.True);
		}

		[Test]
		public void AFolderWithOnlySubFoldersCannotBeInstalledInto() {
			// A folder without files of its own, which the installer of 1.1 accepted and deleted when the installation failed later
			var nestedFile = Path.Combine(_folder, "sub", "keep.txt");
			Directory.CreateDirectory(Path.GetDirectoryName(nestedFile));
			File.WriteAllText(nestedFile, "keep");

			// It is refused, with the folder named
			var result = ServiceManager.ValidateInstallDirectory(_folder);
			Assert.That(result.IsFailure, Is.True);
			Assert.That(result.ErrorMessages.ToDelimittedString(" "), Does.Contain(_folder));
			Assert.That(File.Exists(nestedFile), Is.True);
		}

		[Test]
		public void AnEmptyOrNewFolderCanBeInstalledInto() {
			// The check also fails while the service is installed, which is right for the product and says nothing about the folder
			Assume.That(ServiceManager.IsInstalled(), Is.False, "The BlockchainSQL Server service is installed on this computer.");

			// An empty folder and one that does not exist yet
			Assert.That(ServiceManager.ValidateInstallDirectory(_folder).IsSuccess, Is.True);
			Assert.That(ServiceManager.ValidateInstallDirectory(Path.Combine(_folder, "new")).IsSuccess, Is.True);
		}

		[Test]
		public void TheServiceIsRegisteredWithItsPathInQuotationMarks() {
			// A path with a space, which Windows reads up to the space when it is registered without quotation marks
			var program = Path.Combine(_folder, "Program Files", "BlockchainSQL", "bsql.exe");
			var arguments = ServiceManager.GetCreateServiceArguments(program);

			// The path is one argument, inside quotation marks, after the name that takes it
			Assert.That(arguments, Is.EqualTo(new[] { "create", ServiceManager.ServiceName, "binPath=", $"\"{program}\"", "start=", "auto" }));
		}

		[Test]
		public void UninstallingFromAFolderThatIsNotTheServicesStartsNothingAndDeletesNothing() {
			// A folder that is not the service's, with one program in it. The program is a copy of a harmless Windows tool, because 1.1
			// started the only program of the selected folder.
			var program = Path.Combine(_folder, "program.exe");
			File.Copy(Path.Combine(Environment.SystemDirectory, "where.exe"), program);

			// The window's path refuses because of the folder, and the folder stays
			Assert.That(
				async () => await ServiceManager.LaunchUninstallServiceProcess(_folder),
				Throws.InstanceOf<SoftwareException>().With.Message.Contains(ServiceManager.ServiceName)
			);
			Assert.That(File.Exists(program), Is.True);

			// The command's path refuses in the same way
			Assert.That(
				async () => await ServiceManager.UninstallService(_folder),
				Throws.InstanceOf<SoftwareException>().With.Message.Contains(ServiceManager.ServiceName)
			);
			Assert.That(File.Exists(program), Is.True);
		}
	}
}
