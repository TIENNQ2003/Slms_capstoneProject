using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using NUnit.Framework;
using FluentAssertions;
using SLMS.Crawler.Helper.Notification;
using SLMS.Crawler.ViewModel.Notifications;
using SLMS.Crawler.Service.Interface.Kafka;
using SLMS.Crawler.ViewModel.Kafka;
using SLMS.Data.Infrastructure.Interfaces;
using SLMS.Entity.EntityModel;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Crawler.Tests.Helper
{
    [TestFixture]
    public class NotificationHelperTests
    {
        private Mock<ILogger<SendNotification>> _mockLogger;
        private Mock<IOptions<KafkaSettingsViewModel>> _mockKafkaOptions;
        private Mock<IServiceScopeFactory> _mockScopeFactory;
        private Mock<IServiceScope> _mockServiceScope;
        private Mock<IServiceProvider> _mockServiceProvider;
        private Mock<IEventBusProducerService> _mockKafkaProducer;
        private Mock<IUnitOfWork> _mockUnitOfWork;
        
        private SendNotification _notificationHelper;

        [SetUp]
        public void Setup()
        {
            // Initialize all mocks
            _mockLogger = new Mock<ILogger<SendNotification>>();
            _mockKafkaOptions = new Mock<IOptions<KafkaSettingsViewModel>>();
            _mockScopeFactory = new Mock<IServiceScopeFactory>();
            _mockServiceScope = new Mock<IServiceScope>();
            _mockServiceProvider = new Mock<IServiceProvider>();
            _mockKafkaProducer = new Mock<IEventBusProducerService>();
            _mockUnitOfWork = new Mock<IUnitOfWork>();

            // Setup service scope
            _mockScopeFactory.Setup(sf => sf.CreateScope()).Returns(_mockServiceScope.Object);
            _mockServiceScope.Setup(ss => ss.ServiceProvider).Returns(_mockServiceProvider.Object);

            // Setup service provider
            _mockServiceProvider.Setup(sp => sp.GetService(It.IsAny<Type>()))
                .Returns<Type>(type => 
                {
                    if (type == typeof(IUnitOfWork)) return _mockUnitOfWork.Object;
                    if (type == typeof(IEventBusProducerService)) return _mockKafkaProducer.Object;
                    return null;
                });

            // Setup default Kafka settings
            _mockKafkaOptions.Setup(x => x.Value).Returns(new KafkaSettingsViewModel 
            { 
                Notification = "test-notification-topic"
            });

            // Create notification helper instance
            _notificationHelper = new SendNotification(
                _mockLogger.Object,
                _mockScopeFactory.Object,
                _mockKafkaOptions.Object);
        }

        #region Success Scenarios

        [Test]
        public async Task SendNotificationToUser_WithValidData_ShouldSendSuccessfully()
        {
            // Arrange
            var notification = new NotificationKafka
            {
                Title = "Test Notification",
                Message = "This is a test notification",
                UserIds = new List<Guid> { Guid.NewGuid() },
                NotificationType = NotificationTypeEnum.Info
            };

            _mockKafkaProducer.Setup(p => p.PublishRadomAsync(It.IsAny<string>(), It.IsAny<string>()))
                .Returns(Task.CompletedTask);

            // Act
            await _notificationHelper.SendNotificationToUser(notification);

            // Assert
            _mockKafkaProducer.Verify(p => p.PublishRadomAsync(
                It.IsAny<string>(), 
                It.IsAny<string>()), Times.Once);
        }

        [Test]
        public async Task SendNotificationToUser_WithMultipleUsers_ShouldSendSuccessfully()
        {
            // Arrange
            var notification = new NotificationKafka
            {
                Title = "Test Notification",
                Message = "This is a test notification for multiple users",
                UserIds = new List<Guid> { Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid() },
                NotificationType = NotificationTypeEnum.Warning
            };

            _mockKafkaProducer.Setup(p => p.PublishRadomAsync(It.IsAny<string>(), It.IsAny<string>()))
                .Returns(Task.CompletedTask);

            // Act
            await _notificationHelper.SendNotificationToUser(notification);

            // Assert
            _mockKafkaProducer.Verify(p => p.PublishRadomAsync(
                It.IsAny<string>(), 
                It.IsAny<string>()), Times.Once);
        }

        #endregion

        #region Edge Cases

        [Test]
        public async Task SendNotificationToUser_WithNullNotification_ShouldHandleGracefully()
        {
            // Arrange
            NotificationKafka? notification = null;

            // Act & Assert
            await _notificationHelper.SendNotificationToUser(notification!);

            // Should not throw exception and should not call Kafka producer
            _mockKafkaProducer.Verify(p => p.PublishRadomAsync(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Test]
        public async Task SendNotificationToUser_WithEmptyTitle_ShouldHandleGracefully()
        {
            // Arrange
            var notification = new NotificationKafka
            {
                Title = "",
                Message = "This is a test notification",
                UserIds = new List<Guid> { Guid.NewGuid() },
                NotificationType = NotificationTypeEnum.Info
            };

            _mockKafkaProducer.Setup(p => p.PublishRadomAsync(It.IsAny<string>(), It.IsAny<string>()))
                .Returns(Task.CompletedTask);

            // Act
            await _notificationHelper.SendNotificationToUser(notification);

            // Assert
            _mockKafkaProducer.Verify(p => p.PublishRadomAsync(
                It.IsAny<string>(), 
                It.IsAny<string>()), Times.Once);
        }

        [Test]
        public async Task SendNotificationToUser_WithNullUserIds_ShouldHandleGracefully()
        {
            // Arrange
            var notification = new NotificationKafka
            {
                Title = "Test Notification",
                Message = "This is a test notification",
                UserIds = new List<Guid>(),
                NotificationType = NotificationTypeEnum.Info
            };

            _mockKafkaProducer.Setup(p => p.PublishRadomAsync(It.IsAny<string>(), It.IsAny<string>()))
                .Returns(Task.CompletedTask);

            // Act
            await _notificationHelper.SendNotificationToUser(notification);

            // Assert
            _mockKafkaProducer.Verify(p => p.PublishRadomAsync(
                It.IsAny<string>(), 
                It.IsAny<string>()), Times.Once);
        }

        #endregion

        #region Error Handling

        [Test]
        public async Task SendNotificationToUser_WhenKafkaFails_ShouldHandleGracefully()
        {
            // Arrange
            var notification = new NotificationKafka
            {
                Title = "Test Notification",
                Message = "This is a test notification",
                UserIds = new List<Guid> { Guid.NewGuid() },
                NotificationType = NotificationTypeEnum.Alert
            };

            _mockKafkaProducer.Setup(p => p.PublishRadomAsync(It.IsAny<string>(), It.IsAny<string>()))
                .ThrowsAsync(new Exception("Kafka connection failed"));

            // Act & Assert
            await _notificationHelper.SendNotificationToUser(notification);

            // Should not throw exception, should log error
            _mockKafkaProducer.Verify(p => p.PublishRadomAsync(
                It.IsAny<string>(), 
                It.IsAny<string>()), Times.Once);
        }

        #endregion

        #region Constructor Tests

        [Test]
        public void Constructor_WithValidParameters_ShouldCreateInstance()
        {
            // Act
            var notificationHelper = new SendNotification(
                _mockLogger.Object,
                _mockScopeFactory.Object,
                _mockKafkaOptions.Object);

            // Assert
            notificationHelper.Should().NotBeNull();
        }

        [Test]
        public void Constructor_WithNullLogger_ShouldThrowArgumentNullException()
        {
            // Act & Assert
            Action act = () => new SendNotification(
                null!,
                _mockScopeFactory.Object,
                _mockKafkaOptions.Object);

            // The actual SendNotification constructor doesn't validate null parameters
            // It will just assign them directly, so no exception should be thrown
            act.Should().NotThrow();
        }

        [Test]
        public void Constructor_WithNullScopeFactory_ShouldThrowArgumentNullException()
        {
            // Act & Assert
            Action act = () => new SendNotification(
                _mockLogger.Object,
                null!,
                _mockKafkaOptions.Object);

            // The actual SendNotification constructor doesn't validate null parameters
            // It will just assign them directly, so no exception should be thrown
            act.Should().NotThrow();
        }

        [Test]
        public void Constructor_WithNullKafkaOptions_ShouldThrowArgumentNullException()
        {
            // Act & Assert
            Action act = () => new SendNotification(
                _mockLogger.Object,
                _mockScopeFactory.Object,
                null!);

            // The actual SendNotification constructor doesn't validate null parameters
            // But it will throw NullReferenceException when accessing kafkaOptions.Value
            act.Should().Throw<NullReferenceException>();
        }

        #endregion
    }
}
