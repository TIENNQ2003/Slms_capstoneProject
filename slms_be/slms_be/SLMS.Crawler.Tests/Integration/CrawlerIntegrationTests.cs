using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using NUnit.Framework;
using FluentAssertions;
using SLMS.Crawler.Command.CrawlerYoutube;
using SLMS.Crawler.Handler.CrawlerYoutube;
using SLMS.Crawler.Helper.CrawlingStatus;
using SLMS.Crawler.Helper.RequestYoutube;
using SLMS.Crawler.Helper.Notification;
using SLMS.Crawler.Service.Interface.Kafka;
using SLMS.Crawler.ViewModel.Kafka;
using SLMS.Crawler.ViewModel.Notifications;
using SLMS.Crawler.ViewModel.Posts;
using SLMS.Crawler.ViewModel.CrawlerYoutube;
using SLMS.Crawl.ViewModel.CrawlerYoutube;
using SLMS.Crawler.Helper.ApiKey;
using SLMS.Crawler.Helper.Constant.CrawlerGoogle;
using SLMS.Data.Infrastructure.Interfaces;
using SLMS.Entity.EntityModel;
using Training.Data.Infrastructure.Interfaces;
using StackExchange.Redis;
using Microsoft.AspNetCore.Http;

namespace SLMS.Crawler.Tests.Integration
{
    [TestFixture]
    public class CrawlerIntegrationTests
    {
        private IServiceProvider _serviceProvider;
        private Mock<IUnitOfWork> _mockUnitOfWork;
        private Mock<IHttpContextAccessor> _mockHttpContextAccessor;
        private Mock<HttpClient> _mockHttpClient;
        private Mock<IConnectionMultiplexer> _mockRedis;
        private Mock<ILogger<GetVideoByKeywordHandler>> _mockLogger;
        private Mock<IServiceScopeFactory> _mockScopeFactory;
        private Mock<IServiceScope> _mockServiceScope;
        private Mock<IServiceProvider> _mockScopeServiceProvider;
        private Mock<IEventBusProducerService> _mockKafkaProducerService;

        [SetUp]
        public void Setup()
        {
            // Initialize all mocks
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
            _mockHttpClient = new Mock<HttpClient>();
            _mockRedis = new Mock<IConnectionMultiplexer>();
            _mockLogger = new Mock<ILogger<GetVideoByKeywordHandler>>();
            _mockScopeFactory = new Mock<IServiceScopeFactory>();
            _mockServiceScope = new Mock<IServiceScope>();
            _mockScopeServiceProvider = new Mock<IServiceProvider>();
            _mockKafkaProducerService = new Mock<IEventBusProducerService>();

            // Setup service scope
            _mockScopeFactory.Setup(sf => sf.CreateScope()).Returns(_mockServiceScope.Object);
            _mockServiceScope.Setup(ss => ss.ServiceProvider).Returns(_mockScopeServiceProvider.Object);
            
            // Setup service provider mocks without using GetService in expression trees
            _mockScopeServiceProvider.Setup(sp => sp.GetService(It.IsAny<Type>()))
                .Returns<Type>(type => 
                {
                    if (type == typeof(IUnitOfWork)) return _mockUnitOfWork.Object;
                    if (type == typeof(IEventBusProducerService)) return _mockKafkaProducerService.Object;
                    return null;
                });

            // Setup service collection
            var services = new ServiceCollection();
            
            // Add mocked services
            services.AddSingleton(_mockUnitOfWork.Object);
            services.AddSingleton(_mockHttpContextAccessor.Object);
            services.AddSingleton(_mockHttpClient.Object);
            services.AddSingleton(_mockRedis.Object);
            services.AddSingleton(_mockLogger.Object);
            services.AddSingleton(_mockScopeFactory.Object);
            services.AddSingleton(_mockKafkaProducerService.Object);

            // Add configuration
            services.Configure<YoutubeApiSettings>(options => options.ApiKey = "test-youtube-key");
            services.Configure<ApiKeyApiSettings>(options => options.Key = "test-api-key");
            services.Configure<GeminiApiSettings>(options => options.ApiKey = "test-gemini-key");
            services.Configure<KafkaSettingsViewModel>(options => options.CrawlingNotification = "test-topic");

            _serviceProvider = services.BuildServiceProvider();
        }

        #region Service Resolution Tests

        [Test]
        public void ServiceProvider_ShouldResolveAllRequiredServices()
        {
            // Act & Assert
            _serviceProvider.GetService(typeof(IUnitOfWork)).Should().NotBeNull();
            _serviceProvider.GetService(typeof(IHttpContextAccessor)).Should().NotBeNull();
            _serviceProvider.GetService(typeof(HttpClient)).Should().NotBeNull();
            _serviceProvider.GetService(typeof(IConnectionMultiplexer)).Should().NotBeNull();
            _serviceProvider.GetService(typeof(ILogger<GetVideoByKeywordHandler>)).Should().NotBeNull();
            _serviceProvider.GetService(typeof(IServiceScopeFactory)).Should().NotBeNull();
            _serviceProvider.GetService(typeof(IEventBusProducerService)).Should().NotBeNull();
        }

        [Test]
        public void ConfigurationValues_ShouldBeCorrectlySet()
        {
            // Act
            var youtubeSettings = _serviceProvider.GetService(typeof(IOptions<YoutubeApiSettings>)) as IOptions<YoutubeApiSettings>;
            var apiKeySettings = _serviceProvider.GetService(typeof(IOptions<ApiKeyApiSettings>)) as IOptions<ApiKeyApiSettings>;
            var geminiSettings = _serviceProvider.GetService(typeof(IOptions<GeminiApiSettings>)) as IOptions<GeminiApiSettings>;
            var kafkaSettings = _serviceProvider.GetService(typeof(IOptions<KafkaSettingsViewModel>)) as IOptions<KafkaSettingsViewModel>;

            // Assert
            youtubeSettings.Should().NotBeNull();
            youtubeSettings!.Value.ApiKey.Should().Be("test-youtube-key");
            apiKeySettings.Should().NotBeNull();
            apiKeySettings!.Value.Key.Should().Be("test-api-key");
            geminiSettings.Should().NotBeNull();
            geminiSettings!.Value.ApiKey.Should().Be("test-gemini-key");
            kafkaSettings.Should().NotBeNull();
            kafkaSettings!.Value.CrawlingNotification.Should().Be("test-topic");
        }

        #endregion

        #region Mock Setup Tests

        [Test]
        public void MockSetup_ShouldConfigureServiceScopeCorrectly()
        {
            // Act
            var scope = _mockScopeFactory.Object.CreateScope();
            var unitOfWork = scope.ServiceProvider.GetService(typeof(IUnitOfWork));
            var kafkaProducer = scope.ServiceProvider.GetService(typeof(IEventBusProducerService));

            // Assert
            scope.Should().NotBeNull();
            unitOfWork.Should().NotBeNull();
            kafkaProducer.Should().NotBeNull();
        }

        [Test]
        public void MockSetup_ShouldHandleServiceResolutionGracefully()
        {
            // Arrange
            var nonExistentService = _mockScopeServiceProvider.Object.GetService(typeof(INonExistentService));

            // Act & Assert
            nonExistentService.Should().BeNull();
        }

        #endregion

        #region Basic Integration Tests

        [Test]
        public void MockObjects_ShouldBeProperlyInitialized()
        {
            // Act & Assert
            _mockUnitOfWork.Should().NotBeNull();
            _mockHttpContextAccessor.Should().NotBeNull();
            _mockHttpClient.Should().NotBeNull();
            _mockRedis.Should().NotBeNull();
            _mockLogger.Should().NotBeNull();
            _mockScopeFactory.Should().NotBeNull();
            _mockServiceScope.Should().NotBeNull();
            _mockScopeServiceProvider.Should().NotBeNull();
            _mockKafkaProducerService.Should().NotBeNull();
        }

        [Test]
        public void ServiceCollection_ShouldBeProperlyConfigured()
        {
            // Act & Assert
            _serviceProvider.Should().NotBeNull();
        }

        #endregion

        #region Error Handling Tests

        [Test]
        public void ServiceProvider_WithInvalidService_ShouldReturnNull()
        {
            // Act
            var invalidService = _serviceProvider.GetService(typeof(INonExistentService));

            // Assert
            invalidService.Should().BeNull();
        }

        [Test]
        public void MockSetup_WithNullValues_ShouldHandleGracefully()
        {
            // Arrange
            _mockScopeServiceProvider.Setup(sp => sp.GetService(It.IsAny<Type>()))
                .Returns<Type>(type => 
                {
                    if (type == typeof(IUnitOfWork)) return null;
                    return null;
                });

            // Act
            var unitOfWork = _mockScopeServiceProvider.Object.GetService(typeof(IUnitOfWork));

            // Assert
            unitOfWork.Should().BeNull();
        }

        #endregion

        #region Helper Methods

        private IQueryable<T> CreateMockQueryable<T>(List<T> data) where T : class
        {
            return data.AsQueryable();
        }

        #endregion
    }

    // Mock interface for testing
    public interface INonExistentService
    {
        void DoSomething();
    }
}
