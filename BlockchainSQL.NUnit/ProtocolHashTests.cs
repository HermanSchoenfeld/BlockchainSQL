// Copyright (c) Herman Schoenfeld 2018 - Present. All rights reserved. (https://sphere10.com/products/blockchainsql)
// Author: Herman Schoenfeld <herman@sphere10.com>
//
// Distributed under the GPLv3 software license, see the accompanying file LICENSE
// or visit https://github.com/HermanSchoenfeld/blockchainsql/blob/master/LICENSE
//
// This notice must not be removed when duplicating this file or its contents, in whole or in part.

using System;
using System.Linq;
using System.Text;
using BlockchainSQL.Processing;
using BlockchainSQL.Processing.Domain;
using NUnit.Framework;

namespace BlockchainSQL.NUnit;

[TestFixture]
[NonParallelizable]
public class ProtocolHashTests {

	private const string GenesisHeader = "010000000000000000000000000000000000000000000000000000000000000000000000"
		+ "3BA3EDFD7A7B12B27AC72C3E67768F617FC81BC3888A51323A9FB8AA4B1E5E4A29AB5F49FFFF001D1DAC2B7C";

	[OneTimeSetUp]
	public void InitializeCrypto() {
		// Register the production RIPEMD implementation without starting an application or touching user settings.
		new Sphere10.Framework.CryptoEx.ModuleConfiguration().OnInitialize(null);
	}

	[TestCase("", "E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855")]
	[TestCase("abc", "BA7816BF8F01CFEA414140DE5DAE2223B00361A396177A9CB410FF61F20015AD")]
	public void SHA256MatchesKnownVectors(string input, string expectedHash) {
		var bytes = Encoding.ASCII.GetBytes(input);
		Assert.That(HashingFunctions.SHA256(bytes), Is.EqualTo(Convert.FromHexString(expectedHash)));
	}

	[TestCase("", "9C1185A5C5E9FC54612808977EE8F548B2258D31")]
	[TestCase("abc", "8EB208F7E05D987A9B044A8E98C6B087F15A0BFC")]
	public void RIPEMD160MatchesKnownVectors(string input, string expectedHash) {
		var bytes = Encoding.ASCII.GetBytes(input);
		Assert.That(HashingFunctions.RIPEMD160(bytes), Is.EqualTo(Convert.FromHexString(expectedHash)));
	}

	[Test]
	public void HashFunctionsAcceptEnumerableInput() {
		var input = Encoding.ASCII.GetBytes("abc").Where(_ => true);
		Assert.That(HashingFunctions.SHA256(input), Is.EqualTo(Convert.FromHexString("BA7816BF8F01CFEA414140DE5DAE2223B00361A396177A9CB410FF61F20015AD")));
		Assert.That(HashingFunctions.RIPEMD160(input), Is.EqualTo(Convert.FromHexString("8EB208F7E05D987A9B044A8E98C6B087F15A0BFC")));
	}

	[Test]
	public void GenesisHeaderHashPreservesDatabaseByteOrder() {
		var header = Convert.FromHexString(GenesisHeader);
		Assert.That(header, Has.Length.EqualTo(80));
		Assert.That(HashingFunctions.ComputeBlockHeaderHash(header), Is.EqualTo(BitcoinProtocolHelper.GenesisHash));
		Assert.That(HashingFunctions.BlockHeaderHashString(header), Is.EqualTo(BitcoinProtocolHelper.GenesisHashString));
	}

	[Test]
	public void GenesisHeaderFieldsMatchRawHeaderHash() {
		var header = Convert.FromHexString(GenesisHeader);
		var hash = HashingFunctions.ComputeBlockHeaderHash(1, new byte[32], header.Skip(36).Take(32).ToArray(), 1231006505, 0x1D00FFFF, 2083236893);
		Assert.That(hash, Is.EqualTo(BitcoinProtocolHelper.GenesisHash));
	}

	[Test]
	public void TransactionHashPreservesInternalAndDisplayByteOrder() {
		var transactionBytes = Encoding.ASCII.GetBytes("abc");
		var internalHash = Convert.FromHexString("4F8B42C22DD3729B519BA6F68D2DA7CC5B2D606D05DAED5AD5128CC03E6C6358");
		var databaseHash = internalHash.Reverse().ToArray();

		Assert.That(HashingFunctions.ComputeTransactionHashInternalByteOrder(transactionBytes), Is.EqualTo(internalHash));
		Assert.That(HashingFunctions.ComputeTransactionHash(transactionBytes), Is.EqualTo(databaseHash));
		Assert.That(HashingFunctions.ComputeTransactionHashString(transactionBytes), Is.EqualTo(Convert.ToHexString(databaseHash)));
	}

	[Test]
	public void HashConversionsRoundTripWithoutChangingInput() {
		var original = BitcoinProtocolHelper.GenesisHash.ToArray();
		var internalHash = BitcoinProtocolHelper.ConvertHashStringToInternalOrderBytes(BitcoinProtocolHelper.GenesisHashString);

		Assert.That(internalHash, Is.EqualTo(original.Reverse().ToArray()));
		Assert.That(BitcoinProtocolHelper.ConvertToFriendlyString(internalHash), Is.EqualTo(BitcoinProtocolHelper.GenesisHashString));
		Assert.That(BitcoinProtocolHelper.ConvertHashToInternalOrderBytes(internalHash), Is.EqualTo(original));
		Assert.That(BitcoinProtocolHelper.GenesisHash, Is.EqualTo(original));
	}
}
