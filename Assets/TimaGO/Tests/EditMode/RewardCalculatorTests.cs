using NUnit.Framework;
using TimaGO.Race;

namespace TimaGO.Tests.EditMode
{
    public sealed class RewardCalculatorTests
    {
        [Test]
        public void FirstPlaceRewardIsGreaterThanParticipationReward()
        {
            int first = RewardCalculator.CalculateCoins(1, 120f, 0);
            int fourth = RewardCalculator.CalculateCoins(4, 120f, 0);
            Assert.Greater(first, fourth);
        }

        [Test]
        public void DriftAddsReward()
        {
            int clean = RewardCalculator.CalculateCoins(1, 120f, 0);
            int drift = RewardCalculator.CalculateCoins(1, 120f, 1000);
            Assert.Greater(drift, clean);
        }
    }
}
