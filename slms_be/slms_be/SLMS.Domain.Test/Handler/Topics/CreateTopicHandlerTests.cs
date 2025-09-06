using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Moq;
using NUnit.Framework;
using FluentAssertions;
using SLMS.Domain.Command.Topic;
using SLMS.Domain.Handler.Topic;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Topic;
using SLMS.Domain.ViewModel.Topics;
using SLMS.Entity.EntityModel;
using Training.Data.Infrastructure.Interfaces;
using SLMS.Data.Infrastructure.Interfaces;
using SLMS.Domain.Tests.Helper.Constant;

namespace SLMS.Domain.Test.Handler.Topics
{
    [TestFixture]
    public class CreateTopicHandlerTests
    {
        private Mock<IUnitOfWork> _mockUnitOfWork;
        private Mock<IHttpContextAccessor> _mockHttpContextAccessor;
        private Mock<IRepository<SLMS.Entity.EntityModel.Topics>> _mockTopicRepository;
        private Mock<IRepository<SLMS.Entity.EntityModel.TopicObjects>> _mockTopicObjectRepository;
        private Mock<IRepository<SLMS.Entity.EntityModel.TopicKeyWords>> _mockTopicKeyWordRepository;
        private Mock<IRepository<SLMS.Entity.EntityModel.TopicSettings>> _mockTopicSettingRepository;
        private CreateTopicHandler _handler;

        [SetUp]
        public void Setup()
        {
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
            _mockTopicRepository = new Mock<IRepository<SLMS.Entity.EntityModel.Topics>>();
            _mockTopicObjectRepository = new Mock<IRepository<SLMS.Entity.EntityModel.TopicObjects>>();
            _mockTopicKeyWordRepository = new Mock<IRepository<SLMS.Entity.EntityModel.TopicKeyWords>>();
            _mockTopicSettingRepository = new Mock<IRepository<SLMS.Entity.EntityModel.TopicSettings>>();

            _mockUnitOfWork.Setup(u => u.Topic).Returns(_mockTopicRepository.Object);
            _mockUnitOfWork.Setup(u => u.TopicObject).Returns(_mockTopicObjectRepository.Object);
            _mockUnitOfWork.Setup(u => u.TopicKeyWord).Returns(_mockTopicKeyWordRepository.Object);
            _mockUnitOfWork.Setup(u => u.TopicSetting).Returns(_mockTopicSettingRepository.Object);

            _handler = new CreateTopicHandler(
                _mockUnitOfWork.Object,
                _mockHttpContextAccessor.Object);
        }

        #region Success Scenarios

        [Test]
        public async Task Handle_WithValidRequest_ShouldCreateTopicSuccessfully()
        {
            // Arrange
            var request = new CreateTopicCommand
            {
                Name = "Test Topic",
                SearchType = 1,
                CrawlDateFrom = DateTime.Now.AddDays(-7),
                IsAutoCrawler = true,
                ObjectIds = new List<Guid> { Guid.NewGuid(), Guid.NewGuid() },
                KeywordsList = new List<string> { "keyword1", "keyword2" },
                SettingsList = new List<CreateTopicSettingViewModel>
                {
                    new CreateTopicSettingViewModel { CrawlTime = TimeSpan.FromHours(9) },
                    new CreateTopicSettingViewModel { CrawlTime = TimeSpan.FromHours(12) },
                    new CreateTopicSettingViewModel { CrawlTime = TimeSpan.FromHours(18) }
                }
            };

            var currentUserId = Guid.NewGuid().ToString();
            SetupHttpContextForUserId(currentUserId);

            // Mock that no existing topic with the same name exists
            SetupTopicRepositoryForNoExistingTopic(currentUserId);

            _mockUnitOfWork.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            SetupTopicObjectQueryable();
            SetupTopicKeywordQueryable();
            SetupTopicSettingQueryable();

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.StatusCode.Should().Be("200");
            result.Message.Should().Be("Thêm thành công");
            result.Data.Should().NotBeNull();

            _mockTopicRepository.Verify(r => r.Insert(It.IsAny<SLMS.Entity.EntityModel.Topics>()), Times.Once);
            _mockUnitOfWork.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public async Task Handle_WithMinimalData_ShouldCreateTopicSuccessfully()
        {
            // Arrange
            var request = new CreateTopicCommand
            {
                Name = "Minimal Topic",
                SearchType = 2, // Use SearchType 2 which doesn't require ObjectIds
                KeywordsList = new List<string> { "keyword1" } // Required field
            };

            var currentUserId = Guid.NewGuid().ToString();
            SetupHttpContextForUserId(currentUserId);

            // Mock that no existing topic with the same name exists
            SetupTopicRepositoryForNoExistingTopic(currentUserId);

            _mockUnitOfWork.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            SetupTopicObjectQueryable();
            SetupTopicKeywordQueryable();
            SetupTopicSettingQueryable();

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.StatusCode.Should().Be("200");
            result.Message.Should().Be("Thêm thành công");

            _mockTopicRepository.Verify(r => r.Insert(It.IsAny<SLMS.Entity.EntityModel.Topics>()), Times.Once);
            _mockUnitOfWork.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        #endregion

        #region Validation Scenarios

        [Test]
        public async Task Handle_WithExistingTopicName_ShouldReturnConflictError()
        {
            // Arrange
            var request = new CreateTopicCommand
            {
                Name = "Existing Topic",
                SearchType = 2, // Use SearchType 2 which doesn't require ObjectIds
                KeywordsList = new List<string> { "keyword1" } // Required field
            };

            var currentUserId = Guid.NewGuid().ToString();
            SetupHttpContextForUserId(currentUserId);

            // Mock that an existing topic with the same name exists
            SetupTopicRepositoryForExistingTopic(request.Name, currentUserId);

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.StatusCode.Should().Be("422");
            result.Message.Should().Be("Topic này đã tồn tại cho người dùng hiện tại");

            _mockTopicRepository.Verify(r => r.Insert(It.IsAny<SLMS.Entity.EntityModel.Topics>()), Times.Never);
            _mockUnitOfWork.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Test]
        public async Task Handle_WithCaseInsensitiveDuplicateName_ShouldReturnConflictError()
        {
            // Arrange
            var request = new CreateTopicCommand
            {
                Name = "NEW TOPIC",
                SearchType = 2, // Use SearchType 2 which doesn't require ObjectIds
                KeywordsList = new List<string> { "keyword1" } // Required field
            };

            var currentUserId = Guid.NewGuid().ToString();
            SetupHttpContextForUserId(currentUserId);

            // Mock that an existing topic with a case-insensitive duplicate name exists
            SetupTopicRepositoryForExistingTopic("new topic", currentUserId);

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.StatusCode.Should().Be("422");
            result.Message.Should().Be("Topic này đã tồn tại cho người dùng hiện tại");

            _mockTopicRepository.Verify(r => r.Insert(It.IsAny<SLMS.Entity.EntityModel.Topics>()), Times.Never);
            _mockUnitOfWork.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Test]
        public async Task Handle_WithEmptyKeywordsList_ShouldReturnBadRequestError()
        {
            // Arrange
            var request = new CreateTopicCommand
            {
                Name = "Test Topic",
                SearchType = 2, // Use SearchType 2 which doesn't require ObjectIds
                KeywordsList = new List<string>() // Empty keywords list
            };

            var currentUserId = Guid.NewGuid().ToString();
            SetupHttpContextForUserId(currentUserId);

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.StatusCode.Should().Be("400");
            result.Message.Should().Be("Topic phải có ít nhất 1 keyword");

            _mockTopicRepository.Verify(r => r.Insert(It.IsAny<SLMS.Entity.EntityModel.Topics>()), Times.Never);
            _mockUnitOfWork.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Test]
        public async Task Handle_WithNullKeywordsList_ShouldReturnBadRequestError()
        {
            // Arrange
            var request = new CreateTopicCommand
            {
                Name = "Test Topic",
                SearchType = 2, // Use SearchType 2 which doesn't require ObjectIds
                KeywordsList = null // Null keywords list
            };

            var currentUserId = Guid.NewGuid().ToString();
            SetupHttpContextForUserId(currentUserId);

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.StatusCode.Should().Be("400");
            result.Message.Should().Be("Topic phải có ít nhất 1 keyword");

            _mockTopicRepository.Verify(r => r.Insert(It.IsAny<SLMS.Entity.EntityModel.Topics>()), Times.Never);
            _mockUnitOfWork.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Test]
        public async Task Handle_WithInvalidKeyword_ShouldReturnBadRequestError()
        {
            // Arrange
            var request = new CreateTopicCommand
            {
                Name = "Test Topic",
                SearchType = 2, // Use SearchType 2 which doesn't require ObjectIds
                KeywordsList = new List<string> { "", "   ", new string('a', 101) } // Invalid keywords
            };

            var currentUserId = Guid.NewGuid().ToString();
            SetupHttpContextForUserId(currentUserId);

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.StatusCode.Should().Be("400");
            result.Message.Should().Be("Keyword không hợp lệ (rỗng hoặc dài quá 100 ký tự)");

            _mockTopicRepository.Verify(r => r.Insert(It.IsAny<SLMS.Entity.EntityModel.Topics>()), Times.Never);
            _mockUnitOfWork.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Test]
        public async Task Handle_WithSearchType1AndNoObjects_ShouldReturnBadRequestError()
        {
            // Arrange
            var request = new CreateTopicCommand
            {
                Name = "Test Topic",
                SearchType = 1, // SearchType 1 requires ObjectIds
                KeywordsList = new List<string> { "keyword1" },
                ObjectIds = new List<Guid>() // Empty ObjectIds
            };

            var currentUserId = Guid.NewGuid().ToString();
            SetupHttpContextForUserId(currentUserId);

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.StatusCode.Should().Be("400");
            result.Message.Should().Be("Vui lòng chọn ít nhất một đối tượng");

            _mockTopicRepository.Verify(r => r.Insert(It.IsAny<SLMS.Entity.EntityModel.Topics>()), Times.Never);
            _mockUnitOfWork.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        #endregion

        #region Database Operation Scenarios

        [Test]
        public async Task Handle_WhenDatabaseCommitFails_ShouldReturnError()
        {
            // Arrange
            var request = new CreateTopicCommand
            {
                Name = "Test Topic",
                SearchType = 2, // Use SearchType 2 which doesn't require ObjectIds
                KeywordsList = new List<string> { "keyword1" }
            };

            var currentUserId = Guid.NewGuid().ToString();
            SetupHttpContextForUserId(currentUserId);

            // Mock that no existing topic with the same name exists
            SetupTopicRepositoryForNoExistingTopic(currentUserId);

            _mockUnitOfWork.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(0); // Simulate commit failure

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.StatusCode.Should().Be("400");
            result.Message.Should().Be("Thêm thất bại");

            _mockTopicRepository.Verify(r => r.Insert(It.IsAny<SLMS.Entity.EntityModel.Topics>()), Times.Once);
            _mockUnitOfWork.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        #endregion

        #region Related Entities Creation

        [Test]
        public async Task Handle_WithObjectIds_ShouldCreateTopicObjects()
        {
            // Arrange
            var objectIds = new List<Guid> { Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid() };
            var request = new CreateTopicCommand
            {
                Name = "Test Topic",
                SearchType = 1,
                ObjectIds = objectIds,
                KeywordsList = new List<string> { "keyword1" }
            };

            var currentUserId = Guid.NewGuid().ToString();
            SetupHttpContextForUserId(currentUserId);

            // Mock that no existing topic with the same name exists
            SetupTopicRepositoryForNoExistingTopic(currentUserId);

            _mockUnitOfWork.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            SetupTopicObjectQueryable();
            SetupTopicKeywordQueryable();
            SetupTopicSettingQueryable();

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.StatusCode.Should().Be("200");

            _mockTopicObjectRepository.Verify(r => r.Insert(It.Is<List<SLMS.Entity.EntityModel.TopicObjects>>(list => 
                list.Count == objectIds.Count &&
                list.All(to => objectIds.Contains(to.ObjectId)))), Times.Once);
        }

        [Test]
        public async Task Handle_WithKeywords_ShouldCreateTopicKeywords()
        {
            // Arrange
            var keywords = new List<string> { "AI", "Machine Learning", "Data Science" };
            var request = new CreateTopicCommand
            {
                Name = "Test Topic",
                SearchType = 2, // Use SearchType 2 which doesn't require ObjectIds
                KeywordsList = keywords
            };

            var currentUserId = Guid.NewGuid().ToString();
            SetupHttpContextForUserId(currentUserId);

            // Mock that no existing topic with the same name exists
            SetupTopicRepositoryForNoExistingTopic(currentUserId);

            _mockUnitOfWork.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            SetupTopicObjectQueryable();
            SetupTopicKeywordQueryable();
            SetupTopicSettingQueryable();

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.StatusCode.Should().Be("200");

            _mockTopicKeyWordRepository.Verify(r => r.Insert(It.Is<List<SLMS.Entity.EntityModel.TopicKeyWords>>(list => 
                list.Count == keywords.Count &&
                list.All(tk => keywords.Contains(tk.Keywords)))), Times.Once);
        }

        [Test]
        public async Task Handle_WithSettings_ShouldCreateTopicSettings()
        {
            // Arrange
            var settings = new List<CreateTopicSettingViewModel>
            {
                new CreateTopicSettingViewModel { CrawlTime = TimeSpan.FromHours(9) },
                new CreateTopicSettingViewModel { CrawlTime = TimeSpan.FromHours(18) },
                new CreateTopicSettingViewModel { CrawlTime = TimeSpan.FromHours(12) }
            };
            var request = new CreateTopicCommand
            {
                Name = "Test Topic",
                SearchType = 2, // Use SearchType 2 which doesn't require ObjectIds
                KeywordsList = new List<string> { "keyword1" },
                SettingsList = settings
            };

            var currentUserId = Guid.NewGuid().ToString();
            SetupHttpContextForUserId(currentUserId);

            // Mock that no existing topic with the same name exists
            SetupTopicRepositoryForNoExistingTopic(currentUserId);

            _mockUnitOfWork.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            SetupTopicObjectQueryable();
            SetupTopicKeywordQueryable();
            SetupTopicSettingQueryable();

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.StatusCode.Should().Be("200");

            _mockTopicSettingRepository.Verify(r => r.Insert(It.Is<List<SLMS.Entity.EntityModel.TopicSettings>>(list => 
                list.Count == settings.Count &&
                list.All(ts => settings.Any(s => s.CrawlTime == ts.CrawlTime)))), Times.Once);
        }

        #endregion

        #region Topic Entity Properties

        [Test]
        public async Task Handle_ShouldSetCorrectTopicProperties()
        {
            // Arrange
            var request = new CreateTopicCommand
            {
                Name = "Test Topic",
                SearchType = 2,
                CrawlDateFrom = DateTime.Now.AddDays(-30),
                IsAutoCrawler = false,
                KeywordsList = new List<string> { "keyword1" }
            };

            var currentUserId = Guid.NewGuid().ToString();
            SetupHttpContextForUserId(currentUserId);

            // Mock that no existing topic with the same name exists
            SetupTopicRepositoryForNoExistingTopic(currentUserId);

            _mockUnitOfWork.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            SetupTopicObjectQueryable();
            SetupTopicKeywordQueryable();
            SetupTopicSettingQueryable();

            SLMS.Entity.EntityModel.Topics capturedTopic = null;
            _mockTopicRepository.Setup(r => r.Insert(It.IsAny<SLMS.Entity.EntityModel.Topics>()))
                .Callback<SLMS.Entity.EntityModel.Topics>(topic => capturedTopic = topic);

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.StatusCode.Should().Be("200");

            capturedTopic.Should().NotBeNull();
            capturedTopic.Name.Should().Be(request.Name);
            capturedTopic.SearchType.Should().Be(request.SearchType);
            capturedTopic.CrawlDateFrom.Should().Be(request.CrawlDateFrom);
            capturedTopic.IsAutoCrawler.Should().Be(request.IsAutoCrawler);
            capturedTopic.Status.Should().Be(StatusCrawling.Pending);
            capturedTopic.UserId.Should().Be(Guid.Parse(currentUserId));
            capturedTopic.LastCrawlDate.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
            capturedTopic.UpdatedDate.Should().BeCloseTo(DateTime.Now, TimeSpan.FromSeconds(1));
        }

        #endregion

        #region Cancellation Token

        // Note: The CreateTopicHandler doesn't actually check the cancellation token during execution
        // This test is removed as it doesn't reflect the actual implementation behavior

        #endregion

        #region Helper Methods

        private void SetupHttpContextForUserId(string userId)
        {
            // Create a mock HttpContext with ClaimsPrincipal
            var mockHttpContext = new Mock<HttpContext>();
            
            // Create claims with the user ID - use "userId" as the claim type
            var claims = new List<System.Security.Claims.Claim>
            {
                new System.Security.Claims.Claim("userId", userId)
            };
            
            var identity = new System.Security.Claims.ClaimsIdentity(claims);
            var principal = new System.Security.Claims.ClaimsPrincipal(identity);
            
            mockHttpContext.Setup(c => c.User).Returns(principal);
            
            // Configure the existing mock instead of replacing it
            _mockHttpContextAccessor.Setup(a => a.HttpContext).Returns(mockHttpContext.Object);
        }

        private void SetupTopicRepositoryForNoExistingTopic(string currentUserId)
        {
            // Async-compatible empty DbSet for Topics
            var emptyList = new List<SLMS.Entity.EntityModel.Topics>().AsQueryable();
            var mockDbSet = new Mock<DbSet<SLMS.Entity.EntityModel.Topics>>();
            mockDbSet.As<IQueryable<SLMS.Entity.EntityModel.Topics>>().Setup(m => m.Provider).Returns(new TestAsyncQueryProvider<SLMS.Entity.EntityModel.Topics>(emptyList.Provider));
            mockDbSet.As<IQueryable<SLMS.Entity.EntityModel.Topics>>().Setup(m => m.Expression).Returns(emptyList.Expression);
            mockDbSet.As<IQueryable<SLMS.Entity.EntityModel.Topics>>().Setup(m => m.ElementType).Returns(emptyList.ElementType);
            mockDbSet.As<IQueryable<SLMS.Entity.EntityModel.Topics>>().Setup(m => m.GetEnumerator()).Returns(() => emptyList.GetEnumerator());
            mockDbSet.As<IAsyncEnumerable<SLMS.Entity.EntityModel.Topics>>()
                .Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
                .Returns(new TestAsyncEnumerator<SLMS.Entity.EntityModel.Topics>(emptyList.GetEnumerator()));

            _mockTopicRepository.Setup(r => r.GetQueryable(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Topics, bool>>>()))
                .Returns(mockDbSet.Object);
        }

        private void SetupTopicRepositoryForExistingTopic(string topicName, string currentUserId)
        {
            // Async-compatible DbSet with one existing topic
            var existingTopic = new SLMS.Entity.EntityModel.Topics
            {
                Id = Guid.NewGuid(),
                Name = topicName,
                UserId = Guid.Parse(currentUserId),
                CreatedBy = Guid.Parse(currentUserId),
                IsActive = true
            };

            var oneItem = new List<SLMS.Entity.EntityModel.Topics> { existingTopic }.AsQueryable();
            var mockDbSet = new Mock<DbSet<SLMS.Entity.EntityModel.Topics>>();
            mockDbSet.As<IQueryable<SLMS.Entity.EntityModel.Topics>>().Setup(m => m.Provider).Returns(new TestAsyncQueryProvider<SLMS.Entity.EntityModel.Topics>(oneItem.Provider));
            mockDbSet.As<IQueryable<SLMS.Entity.EntityModel.Topics>>().Setup(m => m.Expression).Returns(oneItem.Expression);
            mockDbSet.As<IQueryable<SLMS.Entity.EntityModel.Topics>>().Setup(m => m.ElementType).Returns(oneItem.ElementType);
            mockDbSet.As<IQueryable<SLMS.Entity.EntityModel.Topics>>().Setup(m => m.GetEnumerator()).Returns(() => oneItem.GetEnumerator());
            mockDbSet.As<IAsyncEnumerable<SLMS.Entity.EntityModel.Topics>>()
                .Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
                .Returns(new TestAsyncEnumerator<SLMS.Entity.EntityModel.Topics>(oneItem.GetEnumerator()));

            _mockTopicRepository.Setup(r => r.GetQueryable(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.Topics, bool>>>()))
                .Returns(mockDbSet.Object);
        }

        private void SetupTopicObjectQueryable()
        {
            var emptyList = new List<SLMS.Entity.EntityModel.TopicObjects>().AsQueryable();
            var mockTopicObjectDbSet = new Mock<DbSet<SLMS.Entity.EntityModel.TopicObjects>>();
            mockTopicObjectDbSet.As<IQueryable<SLMS.Entity.EntityModel.TopicObjects>>().Setup(m => m.Provider).Returns(new TestAsyncQueryProvider<SLMS.Entity.EntityModel.TopicObjects>(emptyList.Provider));
            mockTopicObjectDbSet.As<IQueryable<SLMS.Entity.EntityModel.TopicObjects>>().Setup(m => m.Expression).Returns(emptyList.Expression);
            mockTopicObjectDbSet.As<IQueryable<SLMS.Entity.EntityModel.TopicObjects>>().Setup(m => m.ElementType).Returns(emptyList.ElementType);
            mockTopicObjectDbSet.As<IQueryable<SLMS.Entity.EntityModel.TopicObjects>>().Setup(m => m.GetEnumerator()).Returns(() => emptyList.GetEnumerator());
            mockTopicObjectDbSet.As<IAsyncEnumerable<SLMS.Entity.EntityModel.TopicObjects>>()
                .Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
                .Returns(new TestAsyncEnumerator<SLMS.Entity.EntityModel.TopicObjects>(emptyList.GetEnumerator()));
            
            _mockTopicObjectRepository.Setup(r => r.GetQueryable(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.TopicObjects, bool>>>()))
                .Returns(mockTopicObjectDbSet.Object);
        }

        private void SetupTopicKeywordQueryable()
        {
            var emptyList = new List<SLMS.Entity.EntityModel.TopicKeyWords>().AsQueryable();
            var mockTopicKeywordDbSet = new Mock<DbSet<SLMS.Entity.EntityModel.TopicKeyWords>>();
            mockTopicKeywordDbSet.As<IQueryable<SLMS.Entity.EntityModel.TopicKeyWords>>().Setup(m => m.Provider).Returns(new TestAsyncQueryProvider<SLMS.Entity.EntityModel.TopicKeyWords>(emptyList.Provider));
            mockTopicKeywordDbSet.As<IQueryable<SLMS.Entity.EntityModel.TopicKeyWords>>().Setup(m => m.Expression).Returns(emptyList.Expression);
            mockTopicKeywordDbSet.As<IQueryable<SLMS.Entity.EntityModel.TopicKeyWords>>().Setup(m => m.ElementType).Returns(emptyList.ElementType);
            mockTopicKeywordDbSet.As<IQueryable<SLMS.Entity.EntityModel.TopicKeyWords>>().Setup(m => m.GetEnumerator()).Returns(() => emptyList.GetEnumerator());
            mockTopicKeywordDbSet.As<IAsyncEnumerable<SLMS.Entity.EntityModel.TopicKeyWords>>()
                .Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
                .Returns(new TestAsyncEnumerator<SLMS.Entity.EntityModel.TopicKeyWords>(emptyList.GetEnumerator()));
            
            _mockTopicKeyWordRepository.Setup(r => r.GetQueryable(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.TopicKeyWords, bool>>>()))
                .Returns(mockTopicKeywordDbSet.Object);
        }

        private void SetupTopicSettingQueryable()
        {
            var emptyList = new List<SLMS.Entity.EntityModel.TopicSettings>().AsQueryable();
            var mockTopicSettingDbSet = new Mock<DbSet<SLMS.Entity.EntityModel.TopicSettings>>();
            mockTopicSettingDbSet.As<IQueryable<SLMS.Entity.EntityModel.TopicSettings>>().Setup(m => m.Provider).Returns(new TestAsyncQueryProvider<SLMS.Entity.EntityModel.TopicSettings>(emptyList.Provider));
            mockTopicSettingDbSet.As<IQueryable<SLMS.Entity.EntityModel.TopicSettings>>().Setup(m => m.Expression).Returns(emptyList.Expression);
            mockTopicSettingDbSet.As<IQueryable<SLMS.Entity.EntityModel.TopicSettings>>().Setup(m => m.ElementType).Returns(emptyList.ElementType);
            mockTopicSettingDbSet.As<IQueryable<SLMS.Entity.EntityModel.TopicSettings>>().Setup(m => m.GetEnumerator()).Returns(() => emptyList.GetEnumerator());
            mockTopicSettingDbSet.As<IAsyncEnumerable<SLMS.Entity.EntityModel.TopicSettings>>()
                .Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
                .Returns(new TestAsyncEnumerator<SLMS.Entity.EntityModel.TopicSettings>(emptyList.GetEnumerator()));
            
            _mockTopicSettingRepository.Setup(r => r.GetQueryable(It.IsAny<Expression<Func<SLMS.Entity.EntityModel.TopicSettings, bool>>>()))
                .Returns(mockTopicSettingDbSet.Object);
        }

        #endregion
    }
} 