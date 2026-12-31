// Copyright (c) Herman Schoenfeld 2018 - Present. All rights reserved. (https://sphere10.com/products/blockchainsql)
// Author: Herman Schoenfeld <herman@sphere10.com>
//
// Distributed under the GPLv3 software license, see the accompanying file LICENSE
// or visit https://github.com/HermanSchoenfeld/blockchainsql/blob/master/LICENSE
//
// This notice must not be removed when duplicating this file or its contents, in whole or in part.

using System;
using Sphere10.Framework.Windows;

namespace BlockchainSQL.Server {

	/// <summary>
	/// Attaches the program to the command prompt it was started from, and lets the command run without one when that fails.
	/// </summary>
	/// <remarks>
	/// TEMPORARY, until the Framework's <see cref="AttachToCommandPromptScope"/> no longer throws. Its constructor moves the console's
	/// cursor, which fails with "The handle is invalid" when the console's output is redirected or cannot be used. Up to version 1.2 that
	/// failure ended <c>install</c>, <c>uninstall</c> and <c>web-admin</c> before they did anything. Remove this class and use the scope
	/// directly once BlockchainSQL builds on a Framework that has the fix.
	/// </remarks>
	public class CommandPromptAttachment : IDisposable {
		private IDisposable _scope;

		/// <summary>Whether the program is attached to a command prompt.</summary>
		public bool IsAttached => _scope != null;

		/// <summary>The reason the command prompt could not be used, or null.</summary>
		public Exception Failure { get; private set; }

		/// <summary>Attaches to the command prompt. Returns false, and keeps the reason, when that is not possible; the command goes on.</summary>
		public bool Open() {
			try {
				_scope = Attach();
				return true;
			} catch (Exception error) {
				// A command prompt is a convenience for the person at the keyboard. Nothing that goes wrong with it may stop the command.
				Failure = error;
				return false;
			}
		}

		/// <summary>Attaches to the command prompt through the Framework's scope.</summary>
		protected virtual IDisposable Attach() => new AttachToCommandPromptScope();

		public void Dispose() {
			_scope?.Dispose();
			_scope = null;
		}

	}
}
