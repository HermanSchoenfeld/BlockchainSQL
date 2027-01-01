// Copyright (c) Herman Schoenfeld 2018 - Present. All rights reserved. (https://sphere10.com/products/blockchainsql)
// Author: Herman Schoenfeld <herman@sphere10.com>
//
// Distributed under the GPLv3 software license, see the accompanying file LICENSE
// or visit https://github.com/HermanSchoenfeld/blockchainsql/blob/master/LICENSE
//
// This notice must not be removed when duplicating this file or its contents, in whole or in part.

using BlockchainSQL.Processing;
using NUnit.Framework;

namespace BlockchainSQL.NUnit {
	/// <summary>The trusted node's settings, which the service connects with.</summary>
	[TestFixture]
	public class ServiceNodeSettingsTests {

		[TestCase(0, false)]
		[TestCase(1, true)]
		[TestCase(8333, true)]
		[TestCase(65535, true)]
		[TestCase(65536, false)]
		public void OnlyAPortThatCanBeConnectedToIsAccepted(int port, bool accepted)
			=> Assert.That(new ServiceNodeSettings { Port = port }.Validate().IsSuccess, Is.EqualTo(accepted));
	}
}
