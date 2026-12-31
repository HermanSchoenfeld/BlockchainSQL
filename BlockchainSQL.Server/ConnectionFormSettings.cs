// Copyright (c) Herman Schoenfeld 2018 - Present. All rights reserved. (https://sphere10.com/products/blockchainsql)
// Author: Herman Schoenfeld <herman@sphere10.com>
//
// Distributed under the GPLv3 software license, see the accompanying file LICENSE
// or visit https://github.com/HermanSchoenfeld/blockchainsql/blob/master/LICENSE
//
// This notice must not be removed when duplicating this file or its contents, in whole or in part.

using Sphere10.Framework.Application;

namespace BlockchainSQL.Server {

	/// <summary>
	/// Base of the settings of a window that remembers its last database connection. The connection string, which can hold a password,
	/// is stored encrypted.
	/// </summary>
	/// <remarks>
	/// Until version 1.2 the Generate Database, Block File Scanner, Network Scanner and Diagnostic windows stored it as plain text in
	/// <see cref="ConnectionString"/>. That member stays so that a file of an earlier version still loads: its value is used once and
	/// the next save empties it. A new member holds the encrypted text, because an encrypted member cannot read a plain value.
	/// </remarks>
	public abstract class ConnectionFormSettings : SettingsObject {

		/// <summary>The connection string as versions before 1.2 stored it, in plain text. Read it through <see cref="GetConnectionString"/>.</summary>
		public string ConnectionString { get; set; }

		/// <summary>The connection string, encrypted in storage. Read it through <see cref="GetConnectionString"/>.</summary>
		[EncryptedString]
		public string ProtectedConnectionString { get; set; }

		/// <summary>The remembered connection string, whichever version of the program stored it.</summary>
		public string GetConnectionString() => !string.IsNullOrEmpty(ProtectedConnectionString) ? ProtectedConnectionString : ConnectionString;

		/// <summary>Remembers a connection string in the encrypted member only, and drops a plain one of an earlier version.</summary>
		public void SetConnectionString(string connectionString) {
			ProtectedConnectionString = connectionString;
			ConnectionString = null;
		}

	}
}
