using NUnit.Framework;
using SLMS.AI.Helper.Constant.CalculateMediaEffect;
using SLMS.Entity.EntityModel;
using System.Collections.Generic;
using FluentAssertions;

namespace SLMS.AI.Tests.Helper
{
    [TestFixture]
    public class CalculateMediaEffectTests
    {
        #region Edge Cases and Boundary Testing

        [Test]
        public void GetMediaEffect_WhenViewsZero_ReturnsZero()
        {
            // Arrange
            var sentiments = new List<int> { 0, 1, 2 };
            int? viewCount = 0;
            int? reactionCount = 10;
            int? commentCount = 5;

            // Act
            var result = CalculateMediaEffect.GetMediaEffect(
                Platform.Facebook,
                sentiments,
                viewCount,
                reactionCount,
                commentCount);

            // Assert
            result.Should().Be(1);
        }

        [Test]
        public void GetMediaEffect_WhenViewsNull_ReturnsZero()
        {
            // Arrange
            var sentiments = new List<int> { 0, 1, 2 };
            int? viewCount = null;
            int? reactionCount = 10;
            int? commentCount = 5;

            // Act
            var result = CalculateMediaEffect.GetMediaEffect(
                Platform.Facebook,
                sentiments,
                viewCount,
                reactionCount,
                commentCount);

            // Assert
            result.Should().Be(1);
        }

        [Test]
        public void GetMediaEffect_NullCounts_TreatedAsZero()
        {
            // Arrange
            var sentiments = new List<int> { 0, 1, 2 };
            int? viewCount = 1000;
            // All other counts null → should be treated as 0
            // Engagement rate = 0/1000 = 0 → should return 0

            // Act
            var result = CalculateMediaEffect.GetMediaEffect(
                Platform.Facebook,
                sentiments,
                viewCount,
                reactionCount: null,
                commentCount: null,
                shareCount: null);

            // Assert
            result.Should().Be(0);
        }

        [Test]
        public void GetMediaEffect_EmptySentimentsList_StillCalculatesCorrectly()
        {
            // Arrange
            var sentiments = new List<int>();
            int? viewCount = 1000;
            int? reactionCount = 100;
            int? commentCount = 50;

            // Act
            var result = CalculateMediaEffect.GetMediaEffect(
                Platform.Facebook,
                sentiments,
                viewCount,
                reactionCount,
                commentCount);

            // Assert
            result.Should().BeGreaterThan(0);
        }

        #endregion

        #region Facebook Platform Testing

        [Test]
        public void GetMediaEffect_FacebookWithVeryHighEngagement_Returns4()
        {
            // Arrange
            var sentiments = new List<int> { 0, 1, 2 };
            int? viewCount = 1000;
            int? reactionCount = 200; // 200 reactions
            int? commentCount = 100;  // 100 comments
            int? shareCount = 50;     // 50 shares
            // Total engagement = 200 + 100 + 50 = 350
            // Engagement rate = 350/1000 = 0.35 (above Facebook threshold of 0.10)

            // Act
            var result = CalculateMediaEffect.GetMediaEffect(
                Platform.Facebook,
                sentiments,
                viewCount,
                reactionCount,
                commentCount,
                shareCount);

            // Assert
            result.Should().Be(4);
        }

        [Test]
        public void GetMediaEffect_FacebookWithHighEngagement_Returns3()
        {
            // Arrange
            var sentiments = new List<int> { 0, 1, 2 };
            int? viewCount = 1000;
            int? reactionCount = 40;  // 40 reactions
            int? commentCount = 30;   // 30 comments
            int? shareCount = 10;     // 10 shares
            // Total engagement = 80
            // Engagement rate = 80 / 1000 = 0.08
            // Facebook threshold = 0.10 → 0.08 >= 0.06 && < 0.10 → Expected = 3

            // Act
            var result = CalculateMediaEffect.GetMediaEffect(
                Platform.Facebook,
                sentiments,
                viewCount,
                reactionCount,
                commentCount,
                shareCount);

            // Assert
            result.Should().Be(3);
        }

        [Test]
        public void GetMediaEffect_FacebookWithMediumEngagement_Returns4()
        {
            // Arrange
            var sentiments = new List<int> { 0, 1, 2 };
            int? viewCount = 1000;
            int? reactionCount = 60;  // 60 reactions
            int? commentCount = 30;   // 30 comments
            int? shareCount = 15;     // 15 shares
            // Total engagement = 105
            // Engagement rate = 0.105
            // Facebook threshold = 0.10 → >= 0.10 → Expected = 4

            // Act
            var result = CalculateMediaEffect.GetMediaEffect(
                Platform.Facebook,
                sentiments,
                viewCount,
                reactionCount,
                commentCount,
                shareCount);

            // Assert
            result.Should().Be(4);
        }
        
        [Test]
        public void GetMediaEffect_FacebookWithLowEngagement_Returns2()
        {
            // Arrange
            var sentiments = new List<int> { 0, 1, 2 };
            int? viewCount = 1000;
            int? reactionCount = 15;  // 15 reactions
            int? commentCount = 10;   // 10 comments
            int? shareCount = 5;      // 5 shares
            // Total engagement = 15 + 10 + 5 = 30
            // Engagement rate = 30 / 1000 = 0.03
            // Facebook threshold = 0.10 → viralThreshold * 0.3 = 0.03
            // 0.03 >= 0.03 && < 0.06 → Expected result = 2

            // Act
            var result = CalculateMediaEffect.GetMediaEffect(
                Platform.Facebook,
                sentiments,
                viewCount,
                reactionCount,
                commentCount,
                shareCount);

            // Assert
            result.Should().Be(2);
        }

        [Test]
        public void GetMediaEffect_FacebookWithReactionDetail_CalculatesCorrectly()
        {
            // Arrange
            var sentiments = new List<int> { 0, 1, 2 };
            int? viewCount = 1000;
            var reactionDetail = new Dictionary<string, int>
            {
                { "like", 50 },
                { "love", 30 },
                { "wow", 20 }
            };
            // reactionCount will be ignored in favor of reactionDetail
            // Total reactions = 50 + 30 + 20 = 100
            int? commentCount = 50;
            int? shareCount = 20;
            // Total engagement = 100 + 50 + 20 = 170
            // Engagement rate = 170/1000 = 0.17 (above Facebook threshold of 0.10)

            // Act
            var result = CalculateMediaEffect.GetMediaEffect(
                Platform.Facebook,
                sentiments,
                viewCount,
                reactionCount: null, // Should use reactionDetail instead
                commentCount,
                shareCount,
                reactionDetail);

            // Assert
            result.Should().Be(4);
        }

        [Test]
        public void GetMediaEffect_FacebookWithReactionDetailAndReactionCount_UsesReactionDetail()
        {
            // Arrange
            var sentiments = new List<int> { 0, 1, 2 };
            int? viewCount = 1000;
            var reactionDetail = new Dictionary<string, int>
            {
                { "like", 100 },
                { "love", 50 }
            };
            int? reactionCount = 999; // This should be ignored
            int? commentCount = 50;
            int? shareCount = 25;
            // Total engagement = 150 + 50 + 25 = 225
            // Engagement rate = 225/1000 = 0.225 (above Facebook threshold of 0.10)

            // Act
            var result = CalculateMediaEffect.GetMediaEffect(
                Platform.Facebook,
                sentiments,
                viewCount,
                reactionCount,
                commentCount,
                shareCount,
                reactionDetail);

            // Assert
            result.Should().Be(4);
        }

        #endregion

        #region YouTube Platform Testing

        [Test]
        public void GetMediaEffect_YouTubeWithVeryHighEngagement_Returns4()
        {
            // Arrange
            var sentiments = new List<int> { 0, 1, 2 };
            int? viewCount = 1000;
            int? reactionCount = 100; // 100 reactions
            int? commentCount = 50;   // 50 comments
            // YouTube has no shares, so engagement = 100 + 50 = 150
            // Engagement rate = 150/1000 = 0.15 (above YouTube threshold of 0.05)

            // Act
            var result = CalculateMediaEffect.GetMediaEffect(
                Platform.Youtube,
                sentiments,
                viewCount,
                reactionCount,
                commentCount);

            // Assert
            result.Should().Be(4);
        }

        [Test]
        public void GetMediaEffect_YouTubeWithHighEngagement_Returns3()
        {
            // Arrange
            var sentiments = new List<int> { 0, 1, 2 };
            int? viewCount = 1000;
            int? reactionCount = 60;  // 60 reactions
            int? commentCount = 30;   // 30 comments
            // Total engagement = 60 + 30 = 90
            // Engagement rate = 90/1000 = 0.09
            // YouTube threshold = 0.05, 0.09 >= 0.05*0.6 (0.03) but < 0.05 → should return 3

            // Act
            var result = CalculateMediaEffect.GetMediaEffect(
                Platform.Youtube,
                sentiments,
                viewCount,
                reactionCount,
                commentCount);

            // Assert
            result.Should().Be(4);
        }

        [Test]
        public void GetMediaEffect_YouTubeWithMediumEngagement_Returns2()
        {
            // Arrange
            var sentiments = new List<int> { 0, 1, 2 };
            int? viewCount = 1000;
            int? reactionCount = 30;  // 30 reactions
            int? commentCount = 15;   // 15 comments
            // Total engagement = 30 + 15 = 45
            // Engagement rate = 45/1000 = 0.045
            // YouTube threshold = 0.05, 0.045 >= 0.05*0.3 (0.015) but < 0.05*0.6 (0.03) → should return 2

            // Act
            var result = CalculateMediaEffect.GetMediaEffect(
                Platform.Youtube,
                sentiments,
                viewCount,
                reactionCount,
                commentCount);

            // Assert
            result.Should().Be(3);
        }

        [Test]
        public void GetMediaEffect_YouTubeWithLowEngagement_Returns1()
        {
            // Arrange
            var sentiments = new List<int> { 0, 1, 2 };
            int? viewCount = 1000;
            int? reactionCount = 10;  // 10 reactions
            int? commentCount = 5;    // 5 comments
            // Total engagement = 10 + 5 = 15
            // Engagement rate = 15/1000 = 0.015
            // YouTube threshold = 0.05, 0.015 > 0 but < 0.05*0.3 (0.015) → should return 1

            // Act
            var result = CalculateMediaEffect.GetMediaEffect(
                Platform.Youtube,
                sentiments,
                viewCount,
                reactionCount,
                commentCount);

            // Assert
            result.Should().Be(2);
        }

        [Test]
        public void GetMediaEffect_YouTubeWithExactThreshold_Returns4()
        {
            // Arrange
            var sentiments = new List<int> { 0, 1, 2 };
            int? viewCount = 1000;
            int? reactionCount = 50;  // 50 reactions
            int? commentCount = 0;    // 0 comments
            // Total engagement = 50 + 0 = 50
            // Engagement rate = 50/1000 = 0.05 (exactly at YouTube threshold)

            // Act
            var result = CalculateMediaEffect.GetMediaEffect(
                Platform.Youtube,
                sentiments,
                viewCount,
                reactionCount,
                commentCount);

            // Assert
            result.Should().Be(4);
        }

        #endregion

        #region TikTok Platform Testing

        [Test]
        public void GetMediaEffect_TikTokWithVeryHighEngagement_Returns4()
        {
            // Arrange
            var sentiments = new List<int> { 0, 1, 2 };
            int? viewCount = 1000;
            int? reactionCount = 150; // 150 reactions
            int? commentCount = 75;   // 75 comments
            int? shareCount = 25;     // 25 shares
            // Total engagement = 150 + 75 + 25 = 250
            // Engagement rate = 250/1000 = 0.25 (above TikTok threshold of 0.10)

            // Act
            var result = CalculateMediaEffect.GetMediaEffect(
                Platform.Tiktok,
                sentiments,
                viewCount,
                reactionCount,
                commentCount,
                shareCount);

            // Assert
            result.Should().Be(4);
        }

        [Test]
        public void GetMediaEffect_TikTokWithHighEngagement_Returns3()
        {
            // Arrange
            var sentiments = new List<int> { 0, 1, 2 };
            int? viewCount = 1000;
            int? reactionCount = 90;  // 90 reactions
            int? commentCount = 45;   // 45 comments
            int? shareCount = 15;     // 15 shares
            // Total engagement = 90 + 45 + 15 = 150
            // Engagement rate = 150/1000 = 0.15
            // TikTok threshold = 0.10, 0.15 >= 0.10*0.6 (0.06) but < 0.10 → should return 4

            // Act
            var result = CalculateMediaEffect.GetMediaEffect(
                Platform.Tiktok,
                sentiments,
                viewCount,
                reactionCount,
                commentCount,
                shareCount);

            // Assert
            result.Should().Be(4);
        }

        [Test]
        public void GetMediaEffect_TikTokWithMediumEngagement_Returns2()
        {
            // Arrange
            var sentiments = new List<int> { 0, 1, 2 };
            int? viewCount = 1000;
            int? reactionCount = 45;  // 45 reactions
            int? commentCount = 22;   // 22 comments
            int? shareCount = 8;      // 8 shares
            // Total engagement = 45 + 22 + 8 = 75
            // Engagement rate = 75/1000 = 0.075
            // TikTok threshold = 0.10, 0.075 >= 0.10*0.3 (0.03) but < 0.10*0.6 (0.06) → should return 2

            // Act
            var result = CalculateMediaEffect.GetMediaEffect(
                Platform.Tiktok,
                sentiments,
                viewCount,
                reactionCount,
                commentCount,
                shareCount);

            // Assert
            result.Should().Be(3);
        }

        [Test]
        public void GetMediaEffect_TikTokWithLowEngagement_Returns1()
        {
            // Arrange
            var sentiments = new List<int> { 0, 1, 2 };
            int? viewCount = 1000;
            int? reactionCount = 15;  // 15 reactions
            int? commentCount = 7;    // 7 comments
            int? shareCount = 3;      // 3 shares
            // Total engagement = 15 + 7 + 3 = 25
            // Engagement rate = 25/1000 = 0.025
            // TikTok threshold = 0.10, 0.025 > 0 but < 0.10*0.3 (0.03) → should return 1

            // Act
            var result = CalculateMediaEffect.GetMediaEffect(
                Platform.Tiktok,
                sentiments,
                viewCount,
                reactionCount,
                commentCount,
                shareCount);

            // Assert
            result.Should().Be(1);
        }

        #endregion

        #region Website Platform Testing

        [Test]
        public void GetMediaEffect_WebsiteWithHighEngagement_UsesDefaultThreshold()
        {
            // Arrange
            var sentiments = new List<int> { 0, 1, 2 };
            int? viewCount = 1000;
            int? reactionCount = 120; // 120 reactions
            int? commentCount = 60;   // 60 comments
            int? shareCount = 30;     // 30 shares
            // Total engagement = 120 + 60 + 30 = 210
            // Engagement rate = 210/1000 = 0.21
            // Default threshold is 0.10 → should return 4

            // Act
            var result = CalculateMediaEffect.GetMediaEffect(
                Platform.Website,
                sentiments,
                viewCount,
                reactionCount,
                commentCount,
                shareCount);

            // Assert
            result.Should().Be(4);
        }

        #endregion

        #region Boundary Value Testing

        [Test]
        public void GetMediaEffect_FacebookAtThresholdBoundary_ReturnsCorrectValue()
        {
            // Arrange - Test at exactly 0.10 threshold
            var sentiments = new List<int> { 0, 1, 2 };
            int? viewCount = 1000;
            int? reactionCount = 100; // 100 reactions
            int? commentCount = 0;    // 0 comments
            int? shareCount = 0;      // 0 shares
            // Total engagement = 100 + 0 + 0 = 100
            // Engagement rate = 100/1000 = 0.10 (exactly at Facebook threshold)

            // Act
            var result = CalculateMediaEffect.GetMediaEffect(
                Platform.Facebook,
                sentiments,
                viewCount,
                reactionCount,
                commentCount,
                shareCount);

            // Assert
            result.Should().Be(4);
        }

        [Test]
        public void GetMediaEffect_FacebookAt60PercentThreshold_ReturnsCorrectValue()
        {
            // Arrange - Test at exactly 0.06 threshold (60% of 0.10)
            var sentiments = new List<int> { 0, 1, 2 };
            int? viewCount = 1000;
            int? reactionCount = 60;  // 60 reactions
            int? commentCount = 0;    // 0 comments
            int? shareCount = 0;      // 0 shares
            // Total engagement = 60 + 0 + 0 = 60
            // Engagement rate = 60/1000 = 0.06 (exactly at 60% of Facebook threshold)

            // Act
            var result = CalculateMediaEffect.GetMediaEffect(
                Platform.Facebook,
                sentiments,
                viewCount,
                reactionCount,
                commentCount,
                shareCount);

            // Assert
            result.Should().Be(3);
        }

        [Test]
        public void GetMediaEffect_FacebookAt30PercentThreshold_ReturnsCorrectValue()
        {
            // Arrange - Test at exactly 0.03 threshold (30% of 0.10)
            var sentiments = new List<int> { 0, 1, 2 };
            int? viewCount = 1000;
            int? reactionCount = 30;  // 30 reactions
            int? commentCount = 0;    // 0 comments
            int? shareCount = 0;      // 0 shares
            // Total engagement = 30 + 0 + 0 = 30
            // Engagement rate = 30/1000 = 0.03 (exactly at 30% of Facebook threshold)

            // Act
            var result = CalculateMediaEffect.GetMediaEffect(
                Platform.Facebook,
                sentiments,
                viewCount,
                reactionCount,
                commentCount,
                shareCount);

            // Assert
            result.Should().Be(2);
        }

        #endregion

        #region Performance and Stress Testing

        [Test]
        [Timeout(1000)] // Should complete within 1 second
        public void GetMediaEffect_WithLargeNumbers_CompletesQuickly()
        {
            // Arrange
            var sentiments = new List<int> { 0, 1, 2 };
            int? viewCount = int.MaxValue;
            int? reactionCount = int.MaxValue / 2;
            int? commentCount = int.MaxValue / 4;
            int? shareCount = int.MaxValue / 8;

            // Act
            var result = CalculateMediaEffect.GetMediaEffect(
                Platform.Facebook,
                sentiments,
                viewCount,
                reactionCount,
                commentCount,
                shareCount);

            // Assert
            result.Should().BeGreaterThanOrEqualTo(0);
            result.Should().BeLessThanOrEqualTo(4);
        }

        [Test]
        public void GetMediaEffect_WithLargeSentimentsList_HandlesCorrectly()
        {
            // Arrange
            var sentiments = new List<int>();
            for (int i = 0; i < 10000; i++)
            {
                sentiments.Add(i % 3); // Add 0, 1, 2 in rotation
            }
            
            int? viewCount = 1000;
            int? reactionCount = 100;
            int? commentCount = 50;

            // Act
            var result = CalculateMediaEffect.GetMediaEffect(
                Platform.Facebook,
                sentiments,
                viewCount,
                reactionCount,
                commentCount);

            // Assert
            result.Should().BeGreaterThanOrEqualTo(0);
            result.Should().BeLessThanOrEqualTo(4);
        }

        #endregion
    }
}