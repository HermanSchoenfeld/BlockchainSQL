// Copyright (c) Herman Schoenfeld 2018 - Present. All rights reserved. (https://sphere10.com/products/blockchainsql)
// Author: Herman Schoenfeld <herman@sphere10.com>
//
// Distributed under the GPLv3 software license, see the accompanying file LICENSE
// or visit https://github.com/HermanSchoenfeld/blockchainsql/blob/master/LICENSE
//
// This notice must not be removed when duplicating this file or its contents, in whole or in part.

using BlockchainSQL.Processing;
using NUnit.Framework;
using Sphere10.Framework;

namespace BlockchainSQL.NUnit {
	/// <summary>
	/// Checks who the web explorer takes for its administrator: nobody while none is set, and afterwards only the name and password that
	/// were set, of which the settings keep a hash.
	/// </summary>
	[TestFixture]
	public class WebAdministratorTests {
		private const string Name = "explorer-admin";
		private const string Password = "a-test-password";

		[Test]
		public void NobodyIsTheAdministratorWhileNoneIsSet() {
			// New settings, as the program ships them
			var settings = new WebSettings();
			Assert.That(settings.HasAdministrator, Is.False);

			// Neither the name and password that version 1.1 shipped, nor empty ones, sign in
			Assert.That(settings.IsAdministrator("BSQL_Admin", "BSQL0000"), Is.False);
			Assert.That(settings.IsAdministrator(string.Empty, string.Empty), Is.False);
			Assert.That(settings.IsAdministrator(null, null), Is.False);
		}

		[Test]
		public void OnlyTheNameAndPasswordThatWereSetSignIn() {
			var settings = new WebSettings();
			settings.SetAdministrator(Name, Password);

			// The pair signs in. A wrong password, another name and the pair of version 1.1 do not.
			Assert.That(settings.HasAdministrator, Is.True);
			Assert.That(settings.IsAdministrator(Name, Password), Is.True);
			Assert.That(settings.IsAdministrator(Name, Password + "x"), Is.False);
			Assert.That(settings.IsAdministrator("someone-else", Password), Is.False);
			Assert.That(settings.IsAdministrator(Name, null), Is.False);
			Assert.That(settings.IsAdministrator("BSQL_Admin", "BSQL0000"), Is.False);
		}

		[Test]
		public void TheSettingsKeepAHashAndNotThePassword() {
			var settings = new WebSettings();
			settings.SetAdministrator(Name, Password);
			Assert.That(settings.AdminPasswordHash, Does.StartWith(PasswordHasher.FORMAT_PREFIX));
			Assert.That(settings.AdminPasswordHash, Does.Not.Contain(Password));
		}

		[TestCase("", "a-test-password")]
		[TestCase("   ", "a-test-password")]
		[TestCase("explorer-admin", "short")]
		[TestCase("explorer-admin", "")]
		[TestCase("explorer-admin", null)]
		public void AMissingNameOrAShortPasswordIsRefused(string name, string password) {
			var settings = new WebSettings();
			Assert.That(WebSettings.ValidateAdministrator(name, password).IsFailure, Is.True);
			Assert.That(() => settings.SetAdministrator(name, password), Throws.InstanceOf<SoftwareException>());
			Assert.That(settings.HasAdministrator, Is.False);
		}
	}
}
