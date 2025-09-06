using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using FluentAssertions;
using SLMS.AI.Command.Gemini;
using SLMS.AI.Command.GeminiPrompt;

namespace SLMS.AI.Tests.Command
{
    [TestFixture]
    public class GetSentimentCommentCommandTests
    {
        #region Constructor Tests

        [Test]
        public void GetSentimentCommentCommand_DefaultConstructor_ShouldCreateInstance()
        {
            // Act
            var command = new GetSentimentCommentCommand();

            // Assert
            command.Should().NotBeNull();
            command.PostId.Should().Be(Guid.Empty);
            command.Content.Should().BeNull();
            command.ViewCount.Should().BeNull();
            command.LikeCount.Should().BeNull();
            command.CommentCount.Should().BeNull();
            command.CommentMap.Should().BeNull();
            command.TopicId.Should().Be(Guid.Empty);
        }

        #endregion

        #region Property Tests

        [Test]
        public void GetSentimentCommentCommand_Properties_ShouldBeSettable()
        {
            // Arrange
            var postId = Guid.NewGuid();
            var content = "Test content";
            var viewCount = 1000;
            var likeCount = 100;
            var commentCount = 50;
            var commentMap = new Dictionary<Guid, PromptComment>();
            var topicId = Guid.NewGuid();

            // Act
            var command = new GetSentimentCommentCommand
            {
                PostId = postId,
                Content = content,
                ViewCount = viewCount,
                LikeCount = likeCount,
                CommentCount = commentCount,
                CommentMap = commentMap,
                TopicId = topicId
            };

            // Assert
            command.PostId.Should().Be(postId);
            command.Content.Should().Be(content);
            command.ViewCount.Should().Be(viewCount);
            command.LikeCount.Should().Be(likeCount);
            command.CommentCount.Should().Be(commentCount);
            command.CommentMap.Should().BeSameAs(commentMap);
            command.TopicId.Should().Be(topicId);
        }

        #endregion

        #region Property Validation Tests

        [Test]
        public void GetSentimentCommentCommand_WithValidGuids_ShouldAcceptValues()
        {
            // Arrange
            var postId = Guid.Parse("12345678-1234-1234-1234-123456789012");
            var topicId = Guid.Parse("87654321-4321-4321-4321-210987654321");

            // Act
            var command = new GetSentimentCommentCommand
            {
                PostId = postId,
                TopicId = topicId
            };

            // Assert
            command.PostId.Should().Be(postId);
            command.TopicId.Should().Be(topicId);
        }

        [Test]
        public void GetSentimentCommentCommand_WithEmptyGuids_ShouldAcceptValues()
        {
            // Act
            var command = new GetSentimentCommentCommand
            {
                PostId = Guid.Empty,
                TopicId = Guid.Empty
            };

            // Assert
            command.PostId.Should().Be(Guid.Empty);
            command.TopicId.Should().Be(Guid.Empty);
        }

        [Test]
        public void GetSentimentCommentCommand_WithNullContent_ShouldAcceptValue()
        {
            // Act
            var command = new GetSentimentCommentCommand
            {
                Content = null
            };

            // Assert
            command.Content.Should().BeNull();
        }

        [Test]
        public void GetSentimentCommentCommand_WithEmptyContent_ShouldAcceptValue()
        {
            // Act
            var command = new GetSentimentCommentCommand
            {
                Content = ""
            };

            // Assert
            command.Content.Should().Be("");
        }

        [Test]
        public void GetSentimentCommentCommand_WithLongContent_ShouldAcceptValue()
        {
            // Arrange
            var longContent = new string('A', 10000);

            // Act
            var command = new GetSentimentCommentCommand
            {
                Content = longContent
            };

            // Assert
            command.Content.Should().Be(longContent);
        }

        [Test]
        public void GetSentimentCommentCommand_WithSpecialCharacters_ShouldAcceptValue()
        {
            // Arrange
            var specialContent = "!@#$%^&*()_+-=[]{}|;':\",./<>?";

            // Act
            var command = new GetSentimentCommentCommand
            {
                Content = specialContent
            };

            // Assert
            command.Content.Should().Be(specialContent);
        }

        [Test]
        public void GetSentimentCommentCommand_WithUnicodeContent_ShouldAcceptValue()
        {
            // Arrange
            var unicodeContent = "Hello 世界! Привет! こんにちは! 🌟";

            // Act
            var command = new GetSentimentCommentCommand
            {
                Content = unicodeContent
            };

            // Assert
            command.Content.Should().Be(unicodeContent);
        }

        #endregion

        #region Count Property Tests

        [Test]
        public void GetSentimentCommentCommand_WithZeroCounts_ShouldAcceptValues()
        {
            // Act
            var command = new GetSentimentCommentCommand
            {
                ViewCount = 0,
                LikeCount = 0,
                CommentCount = 0
            };

            // Assert
            command.ViewCount.Should().Be(0);
            command.LikeCount.Should().Be(0);
            command.CommentCount.Should().Be(0);
        }

        [Test]
        public void GetSentimentCommentCommand_WithNegativeCounts_ShouldAcceptValues()
        {
            // Act
            var command = new GetSentimentCommentCommand
            {
                ViewCount = -100,
                LikeCount = -50,
                CommentCount = -25
            };

            // Assert
            command.ViewCount.Should().Be(-100);
            command.LikeCount.Should().Be(-50);
            command.CommentCount.Should().Be(-25);
        }

        [Test]
        public void GetSentimentCommentCommand_WithLargeCounts_ShouldAcceptValues()
        {
            // Act
            var command = new GetSentimentCommentCommand
            {
                ViewCount = int.MaxValue,
                LikeCount = int.MaxValue,
                CommentCount = int.MaxValue
            };

            // Assert
            command.ViewCount.Should().Be(int.MaxValue);
            command.LikeCount.Should().Be(int.MaxValue);
            command.CommentCount.Should().Be(int.MaxValue);
        }

        [Test]
        public void GetSentimentCommentCommand_WithNullCounts_ShouldAcceptValues()
        {
            // Act
            var command = new GetSentimentCommentCommand
            {
                ViewCount = null,
                LikeCount = null,
                CommentCount = null
            };

            // Assert
            command.ViewCount.Should().BeNull();
            command.LikeCount.Should().BeNull();
            command.CommentCount.Should().BeNull();
        }

        #endregion

        #region CommentMap Tests

        [Test]
        public void GetSentimentCommentCommand_WithEmptyCommentMap_ShouldAcceptValue()
        {
            // Arrange
            var emptyCommentMap = new Dictionary<Guid, PromptComment>();

            // Act
            var command = new GetSentimentCommentCommand
            {
                CommentMap = emptyCommentMap
            };

            // Assert
            command.CommentMap.Should().NotBeNull();
            command.CommentMap.Should().BeEmpty();
        }

        [Test]
        public void GetSentimentCommentCommand_WithPopulatedCommentMap_ShouldAcceptValue()
        {
            // Arrange
            var commentMap = new Dictionary<Guid, PromptComment>
            {
                { Guid.NewGuid(), new PromptComment { Id = Guid.NewGuid(), Content = "Comment 1", ReactionCount = 5 } },
                { Guid.NewGuid(), new PromptComment { Id = Guid.NewGuid(), Content = "Comment 2", ReactionCount = 10 } }
            };

            // Act
            var command = new GetSentimentCommentCommand
            {
                CommentMap = commentMap
            };

            // Assert
            command.CommentMap.Should().NotBeNull();
            command.CommentMap.Should().HaveCount(2);
        }

        [Test]
        public void GetSentimentCommentCommand_WithNullCommentMap_ShouldAcceptValue()
        {
            // Act
            var command = new GetSentimentCommentCommand
            {
                CommentMap = null!
            };

            // Assert
            command.CommentMap.Should().BeNull();
        }

        #endregion

        #region Equality Tests

        [Test]
        public void GetSentimentCommentCommand_WithSameValues_ShouldBeEqual()
        {
            // Arrange
            var postId = Guid.NewGuid();
            var topicId = Guid.NewGuid();
            var commentMap = new Dictionary<Guid, PromptComment>();

            var command1 = new GetSentimentCommentCommand
            {
                PostId = postId,
                Content = "Test content",
                ViewCount = 100,
                LikeCount = 50,
                CommentCount = 25,
                CommentMap = commentMap,
                TopicId = topicId
            };

            var command2 = new GetSentimentCommentCommand
            {
                PostId = postId,
                Content = "Test content",
                ViewCount = 100,
                LikeCount = 50,
                CommentCount = 25,
                CommentMap = commentMap,
                TopicId = topicId
            };

            // Assert
            command1.PostId.Should().Be(command2.PostId);
            command1.Content.Should().Be(command2.Content);
            command1.ViewCount.Should().Be(command2.ViewCount);
            command1.LikeCount.Should().Be(command2.LikeCount);
            command1.CommentCount.Should().Be(command2.CommentCount);
            command1.CommentMap.Should().BeSameAs(command2.CommentMap);
            command1.TopicId.Should().Be(command2.TopicId);
        }

        [Test]
        public void GetSentimentCommentCommand_WithDifferentValues_ShouldNotBeEqual()
        {
            // Arrange
            var command1 = new GetSentimentCommentCommand
            {
                PostId = Guid.NewGuid(),
                Content = "Content 1",
                TopicId = Guid.NewGuid()
            };

            var command2 = new GetSentimentCommentCommand
            {
                PostId = Guid.NewGuid(),
                Content = "Content 2",
                TopicId = Guid.NewGuid()
            };

            // Assert
            command1.PostId.Should().NotBe(command2.PostId);
            command1.Content.Should().NotBe(command2.Content);
            command1.TopicId.Should().NotBe(command2.TopicId);
        }

        #endregion

        #region Edge Case Tests

        [Test]
        public void GetSentimentCommentCommand_WithMinIntValues_ShouldAcceptValues()
        {
            // Act
            var command = new GetSentimentCommentCommand
            {
                ViewCount = int.MinValue,
                LikeCount = int.MinValue,
                CommentCount = int.MinValue
            };

            // Assert
            command.ViewCount.Should().Be(int.MinValue);
            command.LikeCount.Should().Be(int.MinValue);
            command.CommentCount.Should().Be(int.MinValue);
        }

        [Test]
        public void GetSentimentCommentCommand_WithVeryLongContent_ShouldAcceptValue()
        {
            // Arrange
            var veryLongContent = new string('A', 100000); // 100KB

            // Act
            var command = new GetSentimentCommentCommand
            {
                Content = veryLongContent
            };

            // Assert
            command.Content.Should().Be(veryLongContent);
            command.Content.Should().HaveLength(100000);
        }

        [Test]
        public void GetSentimentCommentCommand_WithLargeCommentMap_ShouldAcceptValue()
        {
            // Arrange
            var largeCommentMap = new Dictionary<Guid, PromptComment>();
            for (int i = 0; i < 1000; i++)
            {
                largeCommentMap.Add(Guid.NewGuid(), new PromptComment { Id = Guid.NewGuid(), Content = $"Comment {i}", ReactionCount = i });
            }

            // Act
            var command = new GetSentimentCommentCommand
            {
                CommentMap = largeCommentMap
            };

            // Assert
            command.CommentMap.Should().NotBeNull();
            command.CommentMap.Should().HaveCount(1000);
        }

        #endregion

        #region Property Type Tests

        [Test]
        public void GetSentimentCommentCommand_PropertyTypes_ShouldBeCorrect()
        {
            // Act
            var command = new GetSentimentCommentCommand();

            // Assert
            command.PostId.Should().Be(default(Guid));
            command.Content.Should().BeNull();
            command.ViewCount.Should().BeNull();
            command.LikeCount.Should().BeNull();
            command.CommentCount.Should().BeNull();
            command.CommentMap.Should().BeNull();
            command.TopicId.Should().Be(default(Guid));
        }

        #endregion

        #region Immutability Tests

        [Test]
        public void GetSentimentCommentCommand_Properties_ShouldBeMutable()
        {
            // Arrange
            var command = new GetSentimentCommentCommand();
            var originalPostId = command.PostId;
            var originalContent = command.Content;

            // Act
            command.PostId = Guid.NewGuid();
            command.Content = "Modified content";

            // Assert
            command.PostId.Should().NotBe(originalPostId);
            command.Content.Should().NotBe(originalContent);
        }

        #endregion

        #region Performance Tests

        [Test]
        [Timeout(1000)] // Should complete within 1 second
        public void GetSentimentCommentCommand_Creation_ShouldBeFast()
        {
            // Act & Assert
            for (int i = 0; i < 10000; i++)
            {
                var command = new GetSentimentCommentCommand
                {
                    PostId = Guid.NewGuid(),
                    Content = $"Content {i}",
                    TopicId = Guid.NewGuid()
                };

                command.Should().NotBeNull();
            }
        }

        #endregion
    }
} 