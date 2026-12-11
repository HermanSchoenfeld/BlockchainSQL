// Copyright (c) Herman Schoenfeld 2018 - Present. All rights reserved. (https://sphere10.com/products/blockchainsql)
// Author: Herman Schoenfeld <herman@sphere10.com>
//
// Distributed under the GPLv3 software license, see the accompanying file LICENSE
// or visit https://github.com/HermanSchoenfeld/blockchainsql/blob/master/LICENSE
//
// This notice must not be removed when duplicating this file or its contents, in whole or in part.

using NUnit.Framework;

// The assembly's information is written by hand, so the platform its Windows Forms tests need is declared here.
[assembly: System.Runtime.Versioning.SupportedOSPlatform("windows7.0")]

namespace BlockchainSQL.NUnit {
	/// <summary>Initializes native tests with the visual styles the server's entry point uses.</summary>
	[SetUpFixture]
	public sealed class NativeTestEnvironment {
		/// <summary>Enables visual styles before any fixture registers native control classes.</summary>
		[OneTimeSetUp]
		public void InitializeNativeControls() => System.Windows.Forms.Application.EnableVisualStyles();
	}
}
