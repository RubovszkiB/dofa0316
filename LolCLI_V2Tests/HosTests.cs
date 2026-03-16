using Microsoft.VisualStudio.TestTools.UnitTesting;
using LolCLI_V2;

namespace LolCLI_V2Tests
{
    [TestClass]
    public class HosTests
    {
        private const string ParzivalLine = "Parzival;a mágányos Hős;Fighter;A cél a kulcs! A cél a tojás!;500;100";

        [DataTestMethod]
        [DataRow(10, 1400.0)]
        [DataRow(1, 500.0)]
        [DataRow(5, 900.0)]
        [DataRow(18, 2200.0)]
        public void HPertek_CalculatesExpectedHp(int level, double expected)
        {
            var hos = new Hos(ParzivalLine);
            var actual = hos.HPertek(level);
            Assert.AreEqual(expected, actual);
        }
    }
}