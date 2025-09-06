using NUnit.Framework;
using SLMS.AI.Helper.Constant.CalculateMediaCrisis;
using SLMS.Entity.EntityModel;
using System.Collections.Generic;

namespace SLMS.AI.Tests.Helper
{
    [TestFixture]
    public class CalculateMediaCrisisTests
    {
        [Test]
        public void GetMediaCrisis_WhenSentimentsNull_ReturnsNone()
        {
            var result = CalculateMediaCrisis.GetMediaCrisis(
                Platform.Facebook,
                null!, // sentiments = null
                viewCount: 1000,
                reactionCount: 50,
                commentCount: 20,
                mediaEffectScore: 2);

            Assert.That(result, Is.EqualTo(MediaCrisis.None));
        }

        [Test]
        public void GetMediaCrisis_WhenNegativeRatioLow_ReturnsNone()
        {
            var sentiments = new List<int> { 0, 0, 2, 1, 2 }; // 20% negative (1/5)
            var result = CalculateMediaCrisis.GetMediaCrisis(
                Platform.Youtube,
                sentiments,
                viewCount: 1000,
                reactionCount: 50,
                commentCount: 5,
                mediaEffectScore: 2);

            Assert.That(result, Is.EqualTo(MediaCrisis.None));
        }

        [Test]
        public void GetMediaCrisis_WhenNegativeAndAngryHigh_ReturnsCrisis()
        {
            var sentiments = new List<int> { 1, 1, 1, 0, 1 }; // 80% negative
            var reactionDetail = new Dictionary<string, int> { { "angry", 15 }, { "like", 5 } }; // angryRate = 0.75

            var result = CalculateMediaCrisis.GetMediaCrisis(
                Platform.Facebook,
                sentiments,
                viewCount: 1000,
                reactionCount: 20,
                commentCount: 5,
                reactionDetail: reactionDetail,
                mediaEffectScore: 4);

            Assert.That(result, Is.EqualTo(MediaCrisis.Crisis));
        }

        [Test]
        public void GetMediaCrisis_WhenNonFacebookAndHighShareRate_ReturnsWarning()
        {
            var sentiments = new List<int> { 1, 1, 0, 2 }; // 50% negative
            var result = CalculateMediaCrisis.GetMediaCrisis(
                Platform.Tiktok,
                sentiments,
                viewCount: 1000,
                reactionCount: 50,
                commentCount: 4,
                reShareCount: 20,
                mediaEffectScore: 3); // shareRate = 0.02 (> WARNING_SHARE_RATE)

            Assert.That(result, Is.EqualTo(MediaCrisis.Warning));
        }
    }
}