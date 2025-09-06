using Moq;
using NUnit.Framework;
using Microsoft.Extensions.Options;
using SLMS.Domain.Command.MediaEffectSummary;
using SLMS.Domain.Handler.MediaEffectSummary;
using SLMS.Domain.Service.Interface.Kafka;
using SLMS.Domain.ViewModel.Kafka;
using Training.Data.Infrastructure.Interfaces;
using MockQueryable.Moq;

namespace SLMS.Domain.Tests.Handler.MediaEffectSummary
{
    [TestFixture]
    public class GetMediaEffectSummaryHandlerTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private Mock<IEventBusProducerService> _kafkaProducerMock;
        private IOptions<KafkaSettingsViewModel> _kafkaOptions;
        private GetMediaEffectSummaryByPostIdHandler _handler;

        [SetUp]
        public void SetUp()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _kafkaProducerMock = new Mock<IEventBusProducerService>();

            _kafkaOptions = Options.Create(new KafkaSettingsViewModel
            {
                GetMediaEffectSummary = "test-topic"
            });

            _handler = new GetMediaEffectSummaryByPostIdHandler(_unitOfWorkMock.Object, _kafkaOptions, _kafkaProducerMock.Object);
        }

        [Test]
        public async Task Handle_PostNotFound_Returns404()
        {
            // Arrange
            var postId = Guid.NewGuid();
            var posts = new List<SLMS.Entity.EntityModel.Posts>
            {
                new SLMS.Entity.EntityModel.Posts { Id = Guid.NewGuid(), Title = "News about Economy", IsActive = true, PublishDate = DateTime.Now },
                new SLMS.Entity.EntityModel.Posts { Id = Guid.NewGuid(), Title = "Sports update", IsActive = true, PublishDate = DateTime.Now },
            }.AsQueryable();

            var mockPosts = posts.BuildMock().AsQueryable();
            _unitOfWorkMock.Setup(u => u.Post.GetQueryable()).Returns(mockPosts);
            var command = new GetMediaEffectSummaryByPostIdCommand { PostId = postId };
            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.AreEqual("404", result.StatusCode);
            Assert.AreEqual("Bài đăng không tồn tại", result.Message);
        }

        [Test]
        public async Task Handle_PostFound_SendsKafka_Returns202()
        {
            var postId = new Guid();
            // Arrange
            var posts = new List<SLMS.Entity.EntityModel.Posts>
            {
                new SLMS.Entity.EntityModel.Posts { Id = postId, Title = "News about Economy", IsActive = true, PublishDate = DateTime.Now },
                new SLMS.Entity.EntityModel.Posts { Id = Guid.NewGuid(), Title = "Sports update", IsActive = true, PublishDate = DateTime.Now },
            }.AsQueryable();

            var comments = new List<SLMS.Entity.EntityModel.Comments>
            {
                new SLMS.Entity.EntityModel.Comments { PostId = postId, CommentSentimentType = Entity.EntityModel.Sentiment.Positive },
                new SLMS.Entity.EntityModel.Comments { PostId = postId, CommentSentimentType = Entity.EntityModel.Sentiment.Negative },
            }.AsQueryable();

            _unitOfWorkMock.Setup(x => x.Comment.GetQueryable()).Returns(comments);

            var mockPosts = posts.BuildMock().AsQueryable();
            _unitOfWorkMock.Setup(u => u.Post.GetQueryable()).Returns(mockPosts);

            _kafkaProducerMock.Setup(x => x.PublishRoundRobinAsync(It.IsAny<string>(), It.IsAny<string>()))
                              .Returns(Task.CompletedTask);

            var command = new GetMediaEffectSummaryByPostIdCommand { PostId = postId };

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.AreEqual("202", result.StatusCode);
            Assert.AreEqual("Yêu cầu phân tích hiệu ứng truyền thông đã được gửi.", result.Message);
            _kafkaProducerMock.Verify(x => x.PublishRoundRobinAsync("test-topic", It.IsAny<string>()), Times.Once);
        }

        [Test]
        public async Task Handle_ExceptionThrown_Returns500()
        {
            // Arrange
            var postId = new Guid();
            // Arrange
            var posts = new List<SLMS.Entity.EntityModel.Posts>
            {
                new SLMS.Entity.EntityModel.Posts { Id = postId, Title = "News about Economy", IsActive = true, PublishDate = DateTime.Now },
                new SLMS.Entity.EntityModel.Posts { Id = Guid.NewGuid(), Title = "Sports update", IsActive = true, PublishDate = DateTime.Now },
            }.AsQueryable();

            var mockPosts = posts.BuildMock().AsQueryable();
            _unitOfWorkMock
            .Setup(u => u.Post.GetQueryable())
            .Throws(new Exception("Database failure"));

            var command = new GetMediaEffectSummaryByPostIdCommand { PostId = postId };

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.AreEqual("500", result.StatusCode);
            Assert.IsTrue(result.Message.Contains("Có lỗi"));
            Assert.IsTrue(result.Data.ToString().Contains("Database failure"));
        }
    }
}
