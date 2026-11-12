// Copyright (c) Herman Schoenfeld 2018 - Present. All rights reserved. (https://sphere10.com/products/blockchainsql)
// Author: Herman Schoenfeld <herman@sphere10.com>
//
// Distributed under the GPLv3 software license, see the accompanying file LICENSE 
// or visit https://github.com/HermanSchoenfeld/blockchainsql/blob/master/LICENSE
//
// This notice must not be removed when duplicating this file or its contents, in whole or in part.

using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using BlockchainSQL.DataAccess;
using BlockchainSQL.DataObjects;
using BlockchainSQL.Processing;
using NUnit.Framework;
using Sphere10.Framework;
using Sphere10.Framework.Data;

namespace BlockchainSQL.NUnit {

    [TestFixture]
    [Parallelizable(ParallelScope.Children)]
    public class CalculateRewardTests {

        [Test]
        public void Calculate_GenesisReward() {
            Assert.That(BitcoinProtocolHelper.CalculateReward(0), Is.EqualTo(50L * 100000000));
        }
        [Test]
        public void Calculate_100thBlockRward()
        {
            Assert.That(BitcoinProtocolHelper.CalculateReward(100), Is.EqualTo(50L * 100000000));
        }

        [Test]
        public void Calculate_BeforeSplit1()
        {
            Assert.That(BitcoinProtocolHelper.CalculateReward(210000-1), Is.EqualTo(50L * 100000000));
        }


        [Test]
        public void Calculate_Split1()
        {
            Assert.That(BitcoinProtocolHelper.CalculateReward(210000), Is.EqualTo(25L * 100000000));
        }

        [Test]
        public void CalculateAfterSplit1()
        {
            Assert.That(BitcoinProtocolHelper.CalculateReward(210000+1), Is.EqualTo(25L * 100000000));
        }



        [Test]
        public void Calculate_BeforeSplit2()
        {
            Assert.That(BitcoinProtocolHelper.CalculateReward(420000 - 1), Is.EqualTo(25L * 100000000));
        }

        [Test]
        public void Calculate_Split2()
        {
            Assert.That(BitcoinProtocolHelper.CalculateReward(420000), Is.EqualTo(12.5 * 100000000));
        }


        [Test]
        public void Calculate_AfterSplit2()
        {
            Assert.That(BitcoinProtocolHelper.CalculateReward(420000+1), Is.EqualTo((long)(12.5 * 100000000)));
        }


        [Test]
        public void Calculate_BeforeSplit3()
        {
            Assert.That(BitcoinProtocolHelper.CalculateReward(630000 - 1), Is.EqualTo(12.5 * 100000000));
        }

        [Test]
        public void Calculate_Split3()
        {
            Assert.That(BitcoinProtocolHelper.CalculateReward(630000), Is.EqualTo(6.25 * 100000000));
        }


        [Test]
        public void Calculate_AfterSplit3()
        {
            Assert.That(BitcoinProtocolHelper.CalculateReward(630000 + 1), Is.EqualTo(6.25 * 100000000));
        }

    }
}
