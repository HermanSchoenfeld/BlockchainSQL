// Copyright (c) Herman Schoenfeld 2018 - Present. All rights reserved. (https://sphere10.com/products/blockchainsql)
// Author: Herman Schoenfeld <herman@sphere10.com>
//
// Distributed under the GPLv3 software license, see the accompanying file LICENSE
// or visit https://github.com/HermanSchoenfeld/blockchainsql/blob/master/LICENSE
//
// This notice must not be removed when duplicating this file or its contents, in whole or in part.

using System;
using System.IO;
using System.Linq;
using BlockchainSQL.Server;
using NUnit.Framework;
using Sphere10.Framework.Application;

namespace BlockchainSQL.NUnit {
	/// <summary>
	/// Checks, in a scratch settings folder, that a window's remembered connection string is stored encrypted, and that one stored in
	/// plain text by an earlier version is still read and is gone from the file after the next save.
	/// </summary>
	[TestFixture]
	[NonParallelizable]
	public class ConnectionFormSettingsTests {
		private const string Connection = "Data Source=localhost;Initial Catalog=Scratch;User ID=scratch-user;Password=scratch-secret";
		private string _folder;
		private string _previousSecret;

		/// <summary>Creates the scratch settings folder of one test, and gives the encryption a secret when no program has set one.</summary>
		[SetUp]
		public void CreateFolder() {
			_folder = Path.Combine(Path.GetTempPath(), "BlockchainSQL.Tests", Guid.NewGuid().ToString("N"));
			Directory.CreateDirectory(_folder);
			_previousSecret = EncryptedStringAttribute.ApplicationSharedSecret;
			if (string.IsNullOrEmpty(_previousSecret))
				EncryptedStringAttribute.ApplicationSharedSecret = "a secret of the tests";
		}

		/// <summary>Removes the scratch folder of one test and restores the secret.</summary>
		[TearDown]
		public void DeleteFolder() {
			EncryptedStringAttribute.ApplicationSharedSecret = _previousSecret;
			if (Directory.Exists(_folder))
				Directory.Delete(_folder, true);
		}

		[Test]
		public void ARememberedConnectionIsStoredEncrypted() {
			// A window remembers its connection
			var provider = NewProvider();
			var settings = provider.Get<GenerateDatabaseForm.FormSettings>();
			settings.SetConnectionString(Connection);
			settings.Save();

			// No file holds its password, and a fresh read gives the connection back
			Assert.That(StoredText(), Is.Not.Empty.And.Not.Contain("scratch-secret"));
			Assert.That(NewProvider().Get<GenerateDatabaseForm.FormSettings>().GetConnectionString(), Is.EqualTo(Connection));
		}

		[Test]
		public void APlainConnectionOfAnEarlierVersionIsReadAndThenStoredEncrypted() {
			// The file of an earlier version, which had only the plain member
			var provider = NewProvider();
			var earlier = provider.Get<FileScannerFormSettings>();
			earlier.ConnectionString = Connection;
			earlier.Save();
			Assert.That(StoredText(), Does.Contain("scratch-secret"));

			// It is still read, and the save that follows leaves no plain copy
			var settings = NewProvider().Get<FileScannerFormSettings>();
			Assert.That(settings.GetConnectionString(), Is.EqualTo(Connection));
			settings.SetConnectionString(settings.GetConnectionString());
			settings.Save();
			Assert.That(StoredText(), Does.Not.Contain("scratch-secret"));
			Assert.That(NewProvider().Get<FileScannerFormSettings>().GetConnectionString(), Is.EqualTo(Connection));
		}

		// A provider that reads the folder anew, as the next start of the program does
		private ISettingsProvider NewProvider() => new DirectoryFileSettingsProvider(_folder);

		private string StoredText() => string.Concat(Directory.GetFiles(_folder, "*", SearchOption.AllDirectories).Select(File.ReadAllText));
	}
}
