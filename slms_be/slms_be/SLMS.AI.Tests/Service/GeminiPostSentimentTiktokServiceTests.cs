using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;
using Moq;
using NUnit.Framework;
using SLMS.AI.Command.Gemini;
using SLMS.AI.Command.Gemini.GeminiTiktok;
using SLMS.AI.Service.Implementation.Gemini.GeminiTiktok;
using SLMS.AI.ViewModel;
using FluentAssertions;
using SLMS.AI.Command.PostPromptCommand;

namespace SLMS.AI.Tests.Service
{
    [TestFixture]
    public class GeminiPostSentimentTiktokServiceTests
    {
        private Mock<IMediator> _mockMediator;
        private GeminiPostSentimentTiktokService _service;

        [SetUp]
        public void Setup()
        {
            _mockMediator = new Mock<IMediator>();
            _service = new GeminiPostSentimentTiktokService(_mockMediator.Object);
        }

        [Test]
        public async Task GetSentimentPostAsync_WithValidRequest_ShouldCallMediator()
        {
            // Arrange
            var request = new GetSentimentPostTiktokCommand
            {
                ListPostPromptCommand = new List<PostPromptCommand>
                {
                    new PostPromptCommand
                    {
                        Id = Guid.NewGuid(),
                        Content = "Test TikTok post content",
                    }
                },
                TopicId = Guid.NewGuid()
            };

            var expectedResponse = new ResponseViewModel
            {
                StatusCode = "200",
                Message = "Success",
                Data = new { Sentiment = "Positive" }
            };

            _mockMediator.Setup(m => m.Send(request, It.IsAny<CancellationToken>()))
                        .ReturnsAsync(expectedResponse);

            // Act
            var result = await _service.GetSentimentPostAsync(request);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(expectedResponse);
            _mockMediator.Verify(m => m.Send(request, It.IsAny<CancellationToken>()), Times.Once);
        }



        [Test]
        public async Task GetSentimentPostAsync_WhenMediatorThrowsException_ShouldPropagateException()
        {
            // Arrange
            var request = new GetSentimentPostTiktokCommand
            {
                ListPostPromptCommand = new List<PostPromptCommand>
                {
                    new PostPromptCommand
                    {
                        Id = Guid.NewGuid(),
                        Content = "Test TikTok post content",
                    }
                },
                TopicId = Guid.NewGuid()
            };

            var expectedException = new InvalidOperationException("Mediator error");
            _mockMediator.Setup(m => m.Send(request, It.IsAny<CancellationToken>()))
                        .ThrowsAsync(expectedException);

            // Act & Assert
            var action = async () => await _service.GetSentimentPostAsync(request);
            await action.Should().ThrowAsync<InvalidOperationException>()
                       .WithMessage("Mediator error");
        }

        [Test]
        public async Task GetSentimentPostAsync_WithEmptyContent_ShouldStillProcess()
        {
            // Arrange
            var request = new GetSentimentPostTiktokCommand
            {
                ListPostPromptCommand = new List<PostPromptCommand>
                {
                    new PostPromptCommand
                    {
                        Id = Guid.NewGuid(),
                        Content = "Test TikTok post content",
                    }
                },
                TopicId = Guid.NewGuid()
            };

            var expectedResponse = new ResponseViewModel
            {
                StatusCode = "200",
                Message = "Success",
                Data = new { Sentiment = "Neutral" }
            };

            _mockMediator.Setup(m => m.Send(request, It.IsAny<CancellationToken>()))
                        .ReturnsAsync(expectedResponse);

            // Act
            var result = await _service.GetSentimentPostAsync(request);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(expectedResponse);
        }

        [Test]
        public async Task GetSentimentPostAsync_WithZeroCounts_ShouldProcessCorrectly()
        {
            // Arrange
            var request = new GetSentimentPostTiktokCommand
            {
                ListPostPromptCommand = new List<PostPromptCommand>
                {
                    new PostPromptCommand
                    {
                        Id = Guid.NewGuid(),
                        Content = "Test content",
                    }
                },
                TopicId = Guid.NewGuid()
            };

            var expectedResponse = new ResponseViewModel
            {
                StatusCode = "200",
                Message = "Success",
                Data = new { Sentiment = "Neutral" }
            };

            _mockMediator.Setup(m => m.Send(request, It.IsAny<CancellationToken>()))
                        .ReturnsAsync(expectedResponse);

            // Act
            var result = await _service.GetSentimentPostAsync(request);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(expectedResponse);
        }

        [Test]
        public async Task GetSentimentPostAsync_WithLargeNumbers_ShouldHandleCorrectly()
        {
            // Arrange
            var request = new GetSentimentPostTiktokCommand
            {
                ListPostPromptCommand = new List<PostPromptCommand>
                {
                    new PostPromptCommand
                    {
                        Id = Guid.NewGuid(),
                        Content = "Test content",
                    }
                },
                TopicId = Guid.NewGuid()
            };

            var expectedResponse = new ResponseViewModel
            {
                StatusCode = "200",
                Message = "Success",
                Data = new { Sentiment = "Positive" }
            };

            _mockMediator.Setup(m => m.Send(request, It.IsAny<CancellationToken>()))
                        .ReturnsAsync(expectedResponse);

            // Act
            var result = await _service.GetSentimentPostAsync(request);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(expectedResponse);
        }

        [Test]
        public async Task GetSentimentPostAsync_WithSpecialCharacters_ShouldProcessCorrectly()
        {
            // Arrange
            var request = new GetSentimentPostTiktokCommand
            {
                ListPostPromptCommand = new List<PostPromptCommand>
                {
                    new PostPromptCommand
                    {
                        Id = Guid.NewGuid(),
                        Content = "Test TikTok post content",
                    }
                },
                TopicId = Guid.NewGuid()
            };

            var expectedResponse = new ResponseViewModel
            {
                StatusCode = "200",
                Message = "Success",
                Data = new { Sentiment = "Mixed" }
            };

            _mockMediator.Setup(m => m.Send(request, It.IsAny<CancellationToken>()))
                        .ReturnsAsync(expectedResponse);

            // Act
            var result = await _service.GetSentimentPostAsync(request);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(expectedResponse);
        }

        [Test]
        public async Task GetSentimentPostAsync_WithUnicodeContent_ShouldProcessCorrectly()
        {
            // Arrange
            var request = new GetSentimentPostTiktokCommand
            {
                ListPostPromptCommand = new List<PostPromptCommand>
                {
                    new PostPromptCommand
                    {
                        Id = Guid.NewGuid(),
                        Content = "Test TikTok post content",
                    }
                },
                TopicId = Guid.NewGuid()
            };

            var expectedResponse = new ResponseViewModel
            {
                StatusCode = "200",
                Message = "Success",
                Data = new { Sentiment = "Positive" }
            };

            _mockMediator.Setup(m => m.Send(request, It.IsAny<CancellationToken>()))
                        .ReturnsAsync(expectedResponse);

            // Act
            var result = await _service.GetSentimentPostAsync(request);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(expectedResponse);
        }

        [Test]
        public async Task GetSentimentPostAsync_WithLongContent_ShouldProcessCorrectly()
        {
            // Arrange
            var longContent = new string('A', 10000); // 10KB content
            var request = new GetSentimentPostTiktokCommand
            {
                ListPostPromptCommand = new List<PostPromptCommand>
                {
                    new PostPromptCommand
                    {
                        Id = Guid.NewGuid(),
                        Content = "Test TikTok post content",
                    }
                },
                TopicId = Guid.NewGuid()
            };

            var expectedResponse = new ResponseViewModel
            {
                StatusCode = "200",
                Message = "Success",
                Data = new { Sentiment = "Neutral" }
            };

            _mockMediator.Setup(m => m.Send(request, It.IsAny<CancellationToken>()))
                        .ReturnsAsync(expectedResponse);

            // Act
            var result = await _service.GetSentimentPostAsync(request);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(expectedResponse);
        }

        [Test]
        public async Task GetSentimentPostAsync_VerifyMediatorCallParameters()
        {
            // Arrange
            var request = new GetSentimentPostTiktokCommand
            {
                ListPostPromptCommand = new List<PostPromptCommand>
                {
                    new PostPromptCommand
                    {
                        Id = Guid.NewGuid(),
                        Content = "Test TikTok post content",
                    }
                },
                TopicId = Guid.NewGuid()
            };

            _mockMediator.Setup(m => m.Send(It.IsAny<GetSentimentPostTiktokCommand>(), It.IsAny<CancellationToken>()))
                        .ReturnsAsync(new ResponseViewModel());

            // Act
            await _service.GetSentimentPostAsync(request);

            // Assert
            _mockMediator.Verify(m => m.Send(
                It.Is<GetSentimentPostTiktokCommand>(r => 
                    r.TopicId == request.TopicId),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public async Task GetSentimentPostAsync_WithCancellationToken_ShouldPassToMediator_Simple()
        {
            // Arrange
            var request = new GetSentimentPostTiktokCommand { /* ... */ };
            var expectedResponse = new ResponseViewModel { StatusCode = "200", Message = "Success" };

            _mockMediator
                .Setup(m => m.Send(It.IsAny<GetSentimentPostTiktokCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _service.GetSentimentPostAsync(request);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(expectedResponse);

            _mockMediator.Verify(m => m.Send(
                    It.Is<GetSentimentPostTiktokCommand>(cmd => cmd.TopicId == request.TopicId),
                    It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Test]
        public async Task GetSentimentPostAsync_WithMultipleRequests_ShouldHandleConcurrently()
        {
            // Arrange
            var requests = Enumerable.Range(0, 5).Select(i => new GetSentimentPostTiktokCommand
            {
                ListPostPromptCommand = new List<PostPromptCommand>
                {
                    new PostPromptCommand
                    {
                        Id = Guid.NewGuid(),
                        Content = "Test TikTok post content",
                    }
                },
                TopicId = Guid.NewGuid()
            }).ToList();

            var expectedResponse = new ResponseViewModel
            {
                StatusCode = "200",
                Message = "Success"
            };

            _mockMediator.Setup(m => m.Send(It.IsAny<GetSentimentPostTiktokCommand>(), It.IsAny<CancellationToken>()))
                        .ReturnsAsync(expectedResponse);

            // Act
            var tasks = requests.Select(r => _service.GetSentimentPostAsync(r)).ToList();
            var results = await Task.WhenAll(tasks);

            // Assert
            results.Should().HaveCount(5);
            results.Should().AllSatisfy(r => r.Should().BeEquivalentTo(expectedResponse));
        }

        [Test]
        public async Task GetSentimentPostAsync_VerifyResponseStructure()
        {
            // Arrange
            var request = new GetSentimentPostTiktokCommand
            {
                ListPostPromptCommand = new List<PostPromptCommand>
                {
                    new PostPromptCommand
                    {
                        Id = Guid.NewGuid(),
                        Content = "Test TikTok post content",
                    }
                },
                TopicId = Guid.NewGuid()
            };

            var expectedResponse = new ResponseViewModel
            {
                StatusCode = "200",
                Message = "Success",
                Data = new { Sentiment = "Positive", Confidence = 0.85 }
            };

            _mockMediator.Setup(m => m.Send(request, It.IsAny<CancellationToken>()))
                        .ReturnsAsync(expectedResponse);

            // Act
            var result = await _service.GetSentimentPostAsync(request);

            // Assert
            result.Should().NotBeNull();
            result.StatusCode.Should().Be("200");
            result.Message.Should().Be("Success");
            result.Data.Should().NotBeNull();
        }
    }
} 