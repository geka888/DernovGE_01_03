using Microsoft.VisualStudio.TestTools.UnitTesting;

using System;
using Dernov_01_03;
namespace TestMobileOperator
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void TestMethod1()
        {
            var op = new MobileOperator("TestOperator", 10, 100);
            double expectedQuality = 100 * 100 / 10;
            Assert.AreEqual(expectedQuality, op.Quality());
        }
       
    }
}
