//using AutoMapper;
//using Microsoft.AspNetCore.Http;
//using Microsoft.Extensions.Options;
//using MockQueryable.Moq;
//using Moq;
//using SLMS.Domain.Command.Objects;
//using SLMS.Domain.Handler.Objects;
//using SLMS.Domain.ViewModel.CrawlerTiktok;
//using SLMS.Domain.ViewModel.Objects;
//using SLMS.Entity.EntityModel;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Net.Http;
//using System.Security.Claims;
//using System.Threading;
//using System.Threading.Tasks;
//using Training.Data.Infrastructure.Interfaces;
//using NUnit.Framework;

//namespace SLMS.Domain.Tests.Handler.Objects
//{
//    [TestFixture]
//    public class ListingObjectsHandlerTests
//    {
//        private Mock<IUnitOfWork> _unitOfWorkMock;
//        private Mock<IHttpContextAccessor> _httpContextAccessorMock;
//        private Mock<IOptions<TiktokApiSettings>> _tiktokApiSettingsMock;
//        private Mock<HttpClient> _httpClientMock;
//        private ListingObjectsHandler _handler;
//        private string _currentUserId;

//        [SetUp]
//        public void SetUp()
//        {
//            _unitOfWorkMock = new Mock<IUnitOfWork>();
//            _currentUserId = Guid.NewGuid().ToString();
//            _httpContextAccessorMock = CreateMockHttpContextAccessor(_currentUserId);
//            _httpClientMock = new Mock<HttpClient>();

//            _tiktokApiSettingsMock = new Mock<IOptions<TiktokApiSettings>>();
//            //_tiktokApiSettingsMock.Setup(opt => opt.Value).Returns(new TiktokApiSettings
//            //{
//            //    ApiUrl = "https://api.tiktok.com",
//            //    ApiKey = "mock-api-key"
//            //});

//            _handler = new ListingObjectsHandler(
//                _unitOfWorkMock.Object,
//                _httpContextAccessorMock.Object,
//                _tiktokApiSettingsMock.Object,
//                _httpClientMock.Object
//            );
//        }

//        [Test]
//        public async Task Handle_ShouldReturnPagedObjects_WhenDataExists()
//        {
//            // Arrange
//            var objectId = Guid.NewGuid();
//            var userId = Guid.Parse(_currentUserId);

//            var data = new List<SLMS.Entity.EntityModel.Objects>
//            {
//                new SLMS.Entity.EntityModel.Objects
//                {
//                    Id = objectId,
//                    Name = "Test Object 1",
//                    Url = "https://test.com/object1",
//                    ObjectPlatform = Platform.Tiktok,
//                    Type = "User",
//                    UserId = userId,
//                    IsActive = true,
//                    CreatedDate = DateTime.Now
//                },
//                new SLMS.Entity.EntityModel.Objects
//                {
//                    Id = Guid.NewGuid(),
//                    Name = "Test Object 2",
//                    Url = "https://test.com/object2",
//                    ObjectPlatform = Platform.Youtube,
//                    Type = "User",
//                    UserId = userId,
//                    IsActive = true,
//                    CreatedDate = DateTime.Now.AddDays(-1)
//                }
//            }.AsQueryable();

//            var mockData = data.BuildMock().AsQueryable();
//            _unitOfWorkMock.Setup(u => u.Object.GetQueryable()).Returns(mockData);

//            var request = new GetObjectsPaginationCommand
//            {
//                PageIndex = 1,
//                PageSize = 10
//            };

//            // Act
//            var result = await _handler.Handle(request, CancellationToken.None);

//            // Assert
//            Assert.IsNotNull(result);
//            Assert.AreEqual(2, result.Count);
//            Assert.AreEqual(2, result.Items.Count());
//            Assert.AreEqual("Test Object 1", result.Items.First().Name);
//        }

//        [Test]
//        public async Task Handle_WithPlatformFilter_ReturnsObjectsFromSpecificPlatforms()
//        {
//            // Arrange
//            var userId = Guid.Parse(_currentUserId);
//            var data = new List<SLMS.Entity.EntityModel.Objects>
//            {
//                new SLMS.Entity.EntityModel.Objects
//                {
//                    Id = Guid.NewGuid(),
//                    Name = "TikTok Object",
//                    Url = "https://tiktok.com/test",
//                    ObjectPlatform = Platform.Tiktok,
//                    Type = "User",
//                    UserId = userId,
//                    IsActive = true,
//                    CreatedDate = DateTime.Now
//                },
//                new SLMS.Entity.EntityModel.Objects
//                {
//                    Id = Guid.NewGuid(),
//                    Name = "YouTube Object",
//                    Url = "https://youtube.com/test",
//                    ObjectPlatform = Platform.Youtube,
//                    Type = "User",
//                    UserId = userId,
//                    IsActive = true,
//                    CreatedDate = DateTime.Now
//                }
//            }.AsQueryable();

//            var mockData = data.BuildMock().AsQueryable();
//            _unitOfWorkMock.Setup(u => u.Object.GetQueryable()).Returns(mockData);

//            var request = new GetObjectsPaginationCommand
//            {
//                PageIndex = 1,
//                PageSize = 10,
//                Platforms = new List<int> { (int)Platform.Tiktok }
//            };

//            // Act
//            var result = await _handler.Handle(request, CancellationToken.None);

//            // Assert
//            Assert.IsNotNull(result);
//            Assert.AreEqual(1, result.Count);
//            Assert.AreEqual("TikTok Object", result.Items.First().Name);
//            Assert.AreEqual(Platform.Tiktok ,result.Items.First().ObjectPlatform);
//        }

//        [Test]
//        public async Task Handle_WithSearchName_ReturnsFilteredObjects()
//        {
//            // Arrange
//            var userId = Guid.Parse(_currentUserId);
//            var data = new List<SLMS.Entity.EntityModel.Objects>
//            {
//                new SLMS.Entity.EntityModel.Objects
//                {
//                    Id = Guid.NewGuid(),
//                    Name = "Test Video 1",
//                    Url = "https://test.com/video1",
//                    ObjectPlatform = Platform.Tiktok,
//                    Type = "User",
//                    UserId = userId,
//                    IsActive = true,
//                    CreatedDate = DateTime.Now
//                },
//                new SLMS.Entity.EntityModel.Objects
//                {
//                    Id = Guid.NewGuid(),
//                    Name = "Another Object",
//                    Url = "https://test.com/another",
//                    ObjectPlatform = Platform.Youtube,
//                    Type = "User",
//                    UserId = userId,
//                    IsActive = true,
//                    CreatedDate = DateTime.Now
//                }
//            }.AsQueryable();

//            var mockData = data.BuildMock().AsQueryable();
//            _unitOfWorkMock.Setup(u => u.Object.GetQueryable()).Returns(mockData);

//            var request = new GetObjectsPaginationCommand
//            {
//                PageIndex = 1,
//                PageSize = 10,
//                SearchName = "Video"
//            };

//            // Act
//            var result = await _handler.Handle(request, CancellationToken.None);

//            // Assert
//            Assert.IsNotNull(result);
//            Assert.AreEqual(1, result.Count);
//            Assert.AreEqual("Test Video 1", result.Items.First().Name);
//        }

//        [Test]
//        public async Task Handle_WithMultiplePlatforms_ReturnsObjectsFromAllSpecifiedPlatforms()
//        {
//            // Arrange
//            var userId = Guid.Parse(_currentUserId);
//            var data = new List<SLMS.Entity.EntityModel.Objects>
//            {
//                new SLMS.Entity.EntityModel.Objects
//                {
//                    Id = Guid.NewGuid(),
//                    Name = "TikTok Object",
//                    Url = "https://tiktok.com/test",
//                    ObjectPlatform = Platform.Tiktok,
//                    Type = "User",
//                    UserId = userId,
//                    IsActive = true,
//                    CreatedDate = DateTime.Now
//                },
//                new SLMS.Entity.EntityModel.Objects
//                {
//                    Id = Guid.NewGuid(),
//                    Name = "YouTube Object",
//                    Url = "https://youtube.com/test",
//                    ObjectPlatform = Platform.Youtube,
//                    Type = "User",
//                    UserId = userId,
//                    IsActive = true,
//                    CreatedDate = DateTime.Now
//                },
//                new SLMS.Entity.EntityModel.Objects
//                {
//                    Id = Guid.NewGuid(),
//                    Name = "Facebook Object",
//                    Url = "https://facebook.com/test",
//                    ObjectPlatform = Platform.Facebook,
//                    Type = "User",
//                    UserId = userId,
//                    IsActive = true,
//                    CreatedDate = DateTime.Now
//                }
//            }.AsQueryable();

//            var mockData = data.BuildMock().AsQueryable();
//            _unitOfWorkMock.Setup(u => u.Object.GetQueryable()).Returns(mockData);

//            var request = new GetObjectsPaginationCommand
//            {
//                PageIndex = 1,
//                PageSize = 10,
//                Platforms = new List<int> { (int)Platform.Tiktok, (int)Platform.Youtube }
//            };

//            // Act
//            var result = await _handler.Handle(request, CancellationToken.None);

//            // Assert
//            Assert.IsNotNull(result);
//            Assert.AreEqual(2, result.Count);
//            Assert.IsTrue(result.Items.Any(x => x.Name == "TikTok Object"));
//            Assert.IsTrue(result.Items.Any(x => x.Name == "YouTube Object"));
//        }

//        [Test]
//        public async Task Handle_ShouldSetDefaultPagination_WhenPageIndexOrSizeIsZero()
//        {
//            // Arrange
//            var userId = Guid.Parse(_currentUserId);
//            var data = new List<SLMS.Entity.EntityModel.Objects>
//            {
//                new SLMS.Entity.EntityModel.Objects
//                {
//                    Id = Guid.NewGuid(),
//                    Name = "Test Object",
//                    Url = "https://test.com/object",
//                    ObjectPlatform = Platform.Tiktok,
//                    Type = "User",
//                    UserId = userId,
//                    IsActive = true,
//                    CreatedDate = DateTime.Now
//                }
//            }.AsQueryable();

//            var mockData = data.BuildMock().AsQueryable();
//            _unitOfWorkMock.Setup(u => u.Object.GetQueryable()).Returns(mockData);

//            var request = new GetObjectsPaginationCommand
//            {
//                PageIndex = 0, // Should be set to 1
//                PageSize = 0   // Should be set to 10
//            };

//            // Act
//            var result = await _handler.Handle(request, CancellationToken.None);

//            // Assert
//            Assert.IsNotNull(result);
//            Assert.AreEqual(1, result.Count);
//        }

//        [Test]
//        public async Task Handle_ShouldOnlyReturnActiveObjects_ForCurrentUser()
//        {
//            // Arrange
//            var currentUserId = Guid.Parse(_currentUserId);
//            var otherUserId = Guid.NewGuid();

//            var data = new List<SLMS.Entity.EntityModel.Objects>
//            {
//                new SLMS.Entity.EntityModel.Objects
//                {
//                    Id = Guid.NewGuid(),
//                    Name = "Active Object - Current User",
//                    Url = "https://test.com/active",
//                    ObjectPlatform = Platform.Tiktok,
//                    Type = "User",
//                    UserId = currentUserId,
//                    IsActive = true,
//                    CreatedDate = DateTime.Now
//                },
//                new SLMS.Entity.EntityModel.Objects
//                {
//                    Id = Guid.NewGuid(),
//                    Name = "Inactive Object - Current User",
//                    Url = "https://test.com/inactive",
//                    ObjectPlatform = Platform.Tiktok,
//                    Type = "User",
//                    UserId = currentUserId,
//                    IsActive = false,
//                    CreatedDate = DateTime.Now
//                },
//                new SLMS.Entity.EntityModel.Objects
//                {
//                    Id = Guid.NewGuid(),
//                    Name = "Active Object - Other User",
//                    Url = "https://test.com/other",
//                    ObjectPlatform = Platform.Tiktok,
//                    Type = "User",
//                    UserId = otherUserId,
//                    IsActive = true,
//                    CreatedDate = DateTime.Now
//                }
//            }.AsQueryable();

//            var mockData = data.BuildMock().AsQueryable();
//            _unitOfWorkMock.Setup(u => u.Object.GetQueryable()).Returns(mockData);

//            var request = new GetObjectsPaginationCommand
//            {
//                PageIndex = 1,
//                PageSize = 10
//            };

//            // Act
//            var result = await _handler.Handle(request, CancellationToken.None);

//            // Assert
//            Assert.IsNotNull(result);
//            Assert.AreEqual(1, result.Count);
//            Assert.AreEqual("Active Object - Current User", result.Items.First().Name);
//        }

//        [Test]
//        public async Task Handle_ShouldReturnEmptyResult_WhenNoObjectsMatchCriteria()
//        {
//            // Arrange
//            var data = new List<SLMS.Entity.EntityModel.Objects>().AsQueryable();
//            var mockData = data.BuildMock().AsQueryable();
//            _unitOfWorkMock.Setup(u => u.Object.GetQueryable()).Returns(mockData);

//            var request = new GetObjectsPaginationCommand
//            {
//                PageIndex = 1,
//                PageSize = 10
//            };

//            // Act
//            var result = await _handler.Handle(request, CancellationToken.None);

//            // Assert
//            Assert.IsNotNull(result);
//            Assert.AreEqual(0, result.Count);
//            Assert.IsEmpty(result.Items);
//        }

//        [Test]
//        public async Task Handle_ShouldOrderByCreatedDateDescending()
//        {
//            // Arrange
//            var userId = Guid.Parse(_currentUserId);
//            var olderDate = DateTime.Now.AddDays(-2);
//            var newerDate = DateTime.Now;

//            var data = new List<SLMS.Entity.EntityModel.Objects>
//            {
//                new SLMS.Entity.EntityModel.Objects
//                {
//                    Id = Guid.NewGuid(),
//                    Name = "Older Object",
//                    Url = "https://test.com/older",
//                    ObjectPlatform = Platform.Tiktok,
//                    Type = "User",
//                    UserId = userId,
//                    IsActive = true,
//                    CreatedDate = olderDate
//                },
//                new SLMS.Entity.EntityModel.Objects
//                {
//                    Id = Guid.NewGuid(),
//                    Name = "Newer Object",
//                    Url = "https://test.com/newer",
//                    ObjectPlatform = Platform.Tiktok,
//                    Type = "User",
//                    UserId = userId,
//                    IsActive = true,
//                    CreatedDate = newerDate
//                }
//            }.AsQueryable();

//            var mockData = data.BuildMock().AsQueryable();
//            _unitOfWorkMock.Setup(u => u.Object.GetQueryable()).Returns(mockData);

//            var request = new GetObjectsPaginationCommand
//            {
//                PageIndex = 1,
//                PageSize = 10
//            };

//            // Act
//            var result = await _handler.Handle(request, CancellationToken.None);

//            // Assert
//            Assert.IsNotNull(result);
//            Assert.AreEqual(2, result.Count);
//            Assert.AreEqual("Newer Object", result.Items.First().Name);
//            Assert.AreEqual("Older Object", result.Items.Last().Name);
//        }

//        private static Mock<IHttpContextAccessor> CreateMockHttpContextAccessor(string userId)
//        {
//            var claims = new List<Claim> { new Claim(ClaimTypes.NameIdentifier, userId) };
//            var identity = new ClaimsIdentity(claims, "Test");
//            var principal = new ClaimsPrincipal(identity);

//            var context = new DefaultHttpContext { User = principal };

//            var accessorMock = new Mock<IHttpContextAccessor>();
//            accessorMock.Setup(a => a.HttpContext).Returns(context);
//            return accessorMock;
//        }
//    }
//}