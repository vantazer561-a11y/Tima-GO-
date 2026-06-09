using NUnit.Framework;
using TimaGO.Save;

namespace TimaGO.Tests.EditMode
{
    public sealed class SaveDataTests
    {
        [Test]
        public void StarterCarIsUnlocked()
        {
            var data = new SaveData();
            Assert.Contains("street_x", data.unlockedCars);
        }

        [Test]
        public void StarterTrackIsUnlocked()
        {
            var data = new SaveData();
            Assert.Contains("neon_city", data.unlockedTracks);
        }
    }
}
