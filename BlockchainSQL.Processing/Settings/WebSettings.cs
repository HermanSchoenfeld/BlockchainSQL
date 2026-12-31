// Copyright (c) Herman Schoenfeld 2018 - Present. All rights reserved. (https://sphere10.com/products/blockchainsql)
// Author: Herman Schoenfeld <herman@sphere10.com>
//
// Distributed under the GPLv3 software license, see the accompanying file LICENSE 
// or visit https://github.com/HermanSchoenfeld/blockchainsql/blob/master/LICENSE
//
// This notice must not be removed when duplicating this file or its contents, in whole or in part.

using Sphere10.Framework;
using Sphere10.Framework.Application;
using Sphere10.Framework.Data;
using System.ComponentModel;

namespace BlockchainSQL.Processing {
	public class WebSettings : SettingsObject {
		public bool Enabled { get; set; } = true;

		public int Port { get; set; } = 5000;

		public DBMSType WebDBMSType { get; set; } = DBMSType.SQLServer;

		[EncryptedString]
		public string WebDatabaseConnectionString { get; set; } = "";


		public DBMSType BlockchainDBMSType { get; set; } = DBMSType.SQLServer;

		[EncryptedString]
		public string BlockchainDatabaseConnectionString { get; set; } = "";

		public bool SaveQueries { get; set; } = true;

		/// <summary>The fewest characters an administrator password may have.</summary>
		public const int MinimumAdminPasswordLength = 8;

		/// <summary>The name of the web explorer's administrator, who alone may change its database connections. Empty when none is set.</summary>
		public string AdminUsername { get; set; } = "";

		/// <summary>The salted hash of the administrator's name and password, as <see cref="PasswordHasher"/> makes it. Empty when none is set.</summary>
		/// <remarks>
		/// Until version 1.2 the web explorer shipped with a fixed administrator name and password in its <c>appsettings.json</c> and
		/// compared them as plain text. No password is shipped any more: the installation sets one, and without one nobody can sign in.
		/// </remarks>
		public string AdminPasswordHash { get; set; } = "";

		/// <summary>Whether an administrator has been set, so that somebody can sign in to the web explorer.</summary>
		public bool HasAdministrator => !string.IsNullOrEmpty(AdminUsername) && !string.IsNullOrEmpty(AdminPasswordHash);

		/// <summary>Checks a proposed administrator name and password.</summary>
		public static Result ValidateAdministrator(string username, string password) {
			var result = Result.Default;
			if (string.IsNullOrWhiteSpace(username))
				result.AddError("Enter a name for the web explorer's administrator.");
			if ((password ?? string.Empty).Length < MinimumAdminPasswordLength)
				result.AddError("The administrator password needs at least {0} characters.", MinimumAdminPasswordLength);
			return result;
		}

		/// <summary>Sets the administrator. Only the salted hash of the name and password is kept.</summary>
		public void SetAdministrator(string username, string password) {
			var validation = ValidateAdministrator(username, password);
			if (validation.IsFailure)
				throw new SoftwareException(validation);
			AdminUsername = username.Trim();
			AdminPasswordHash = PasswordHasher.CreateHash(AdminUsername, password);
		}

		/// <summary>Whether a name and password are the administrator's. Nobody is, while no administrator is set.</summary>
		public bool IsAdministrator(string username, string password) {
			// The hash is derived in every case, so an answer does not come faster when no administrator is set or the name is wrong
			var known = HasAdministrator && string.Equals(username?.Trim(), AdminUsername, System.StringComparison.Ordinal);
			var matches = PasswordHasher.ValidatePassword(AdminUsername, password ?? string.Empty, known ? AdminPasswordHash : PasswordHasher.PlaceholderHash);
			return known && matches;
		}

	}
}


