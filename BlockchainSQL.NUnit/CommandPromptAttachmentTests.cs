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

namespace BlockchainSQL.NUnit {

	/// <summary>
	/// A command prompt that cannot be used must not stop a command. Until version 1.2 the failure of the console's cursor calls ended
	/// <c>install</c>, <c>uninstall</c> and <c>web-admin</c> before they did anything.
	/// </summary>
	[TestFixture]
	public class CommandPromptAttachmentTests {

		[Test]
		public void AConsoleThatCannotBeUsedDoesNotStopTheCommand() {
			using var attachment = new FailingAttachment();

			Assert.That(attachment.Open(), Is.False);
			Assert.That(attachment.IsAttached, Is.False);
			Assert.That(attachment.Failure, Is.InstanceOf<IOException>());
			Assert.That(attachment.Failure.Message, Is.EqualTo("The handle is invalid."));
		}

		[Test]
		public void AnAttachedConsoleIsReleasedOnce() {
			var scope = new CountingScope();
			var attachment = new WorkingAttachment(scope);

			Assert.That(attachment.Open(), Is.True);
			Assert.That(attachment.IsAttached, Is.True);
			Assert.That(attachment.Failure, Is.Null);

			attachment.Dispose();
			attachment.Dispose();
			Assert.That(scope.Disposals, Is.EqualTo(1));
			Assert.That(attachment.IsAttached, Is.False);
		}

		[Test]
		public void DisposingWithoutAConsoleDoesNothing() {
			var attachment = new FailingAttachment();
			attachment.Open();

			Assert.That(attachment.Dispose, Throws.Nothing);
		}

		private sealed class FailingAttachment : CommandPromptAttachment {
			protected override IDisposable Attach() => throw new IOException("The handle is invalid.");
		}

		private sealed class WorkingAttachment : CommandPromptAttachment {
			private readonly IDisposable _scope;

			public WorkingAttachment(IDisposable scope) {
				_scope = scope;
			}

			protected override IDisposable Attach() => _scope;
		}

		private sealed class CountingScope : IDisposable {
			public int Disposals { get; private set; }

			public void Dispose() => Disposals++;
		}

	}
}
