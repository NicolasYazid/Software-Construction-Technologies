using System.Linq;

using GinRummy.Domain.Shared;
using NUnit.Framework;

namespace GinRummy.Server.Tests.Domain
{
    [TestFixture]
    public class SecureRandomTests
    {
        private const int DrawCount = 1000;
        private const int LowerBound = 1000;
        private const int UpperBound = 1010;

        [Test]
        public void Test_Next_ManyDraws_StaysInsideTheRange()
        {
            SecureRandom random = new SecureRandom();

            bool isEachDrawInRange = Enumerable.Range(0, DrawCount)
                .Select(draw => random.Next(LowerBound, UpperBound))
                .All(value => (value >= LowerBound) && (value < UpperBound)) ? true : false;

            Assert.IsTrue(isEachDrawInRange);
        }
    }
}
