using AutoMapper;
using Microsoft.AspNetCore.Http;
using MockQueryable.Moq;
using Moq;
using NUnit.Framework;
using SLMS.Domain.Command.ApiKeys;
using SLMS.Domain.Command.Posts;
using SLMS.Domain.Handler.ApiKeys;
using SLMS.Domain.Handler.Posts;
using SLMS.Domain.ViewModel.Objects;
using SLMS.Domain.ViewModel.Topics;
using SLMS.Entity.EntityModel;
using System.Reflection;
using System.Security.Claims;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Tests.Handler.Posts
{
    [TestFixture]
    public class ListingPostHandlerTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private IMapper _mapper;
        private ListingPostHandler _handler;

        [SetUp]
        public void SetUp()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _mapper = ConfigureMapper();

            // Mock HttpContextAccessor có sẵn userId
            var httpContextAccessor = CreateMockHttpContextAccessor();

            // Giả dữ liệu topic của user
            var userId = httpContextAccessor.Object.HttpContext.User.FindFirst("userId")!.Value;
            var topics = new List<SLMS.Entity.EntityModel.Topics>
    {
        new SLMS.Entity.EntityModel.Topics
        {
            Id = Guid.NewGuid(),
            UserId = Guid.Parse(userId),
            Name = "Topic of User"
        }
    }.AsQueryable();

            var mockTopics = topics.BuildMock().AsQueryable();
            _unitOfWorkMock.Setup(u => u.Topic.GetQueryable()).Returns(mockTopics);

            // Handler mặc định cho test
            _handler = new ListingPostHandler(_unitOfWorkMock.Object, _mapper, httpContextAccessor.Object);
        }


        [Test]
        public async Task Handle_ShouldReturn401_WhenUserNotLogged()
        {
            // Arrange
            var posts = new List<SLMS.Entity.EntityModel.Posts>
    {
        new SLMS.Entity.EntityModel.Posts { Id = Guid.NewGuid(), Title = "Post 1", IsActive = true, PublishDate = DateTime.Now }
    }.AsQueryable();

            var mockPosts = posts.BuildMock().AsQueryable();
            _unitOfWorkMock.Setup(u => u.Post.GetQueryable()).Returns(mockPosts);

            // Context rỗng (no claims)
            var emptyContextAccessor = new Mock<IHttpContextAccessor>();
            emptyContextAccessor.Setup(a => a.HttpContext).Returns(new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity())
            });

            // Tạo handler mới với context rỗng
            var handler = new ListingPostHandler(_unitOfWorkMock.Object, _mapper, emptyContextAccessor.Object);

            var request = new GetPostsPaginationCommand { PageIndex = 1, PageSize = 10 };

            // Assert
            Assert.ThrowsAsync<UnauthorizedAccessException>(async () =>
                await handler.Handle(request, CancellationToken.None)
            );
        }

        [Test]
        public async Task Handle_ShouldReturnCorrectPagination_WhenGivenValidRequest()
        {
            // Lấy topicId của user đã mock trong SetUp
            var userId = _handler.GetType()
                .GetField("_httpContext", BindingFlags.NonPublic | BindingFlags.Instance)
                ?.GetValue(_handler) as IHttpContextAccessor
                ?? throw new Exception("HttpContextAccessor not found");

            var currentUserId = userId.HttpContext.User.FindFirst("userId")!.Value;
            var topicIdOfUser = _unitOfWorkMock.Object.Topic.GetQueryable().First().Id;

            var posts = new List<SLMS.Entity.EntityModel.Posts>
    {
        new SLMS.Entity.EntityModel.Posts
        {
            Id = Guid.NewGuid(),
            Title = "Post 1",
            IsActive = true,
            PublishDate = DateTime.Now,
            Object = new SLMS.Entity.EntityModel.Objects { Id = Guid.NewGuid(), Name = "Object 1" },
            TopicId = topicIdOfUser, // phải khớp với topic của user
            Topic = new SLMS.Entity.EntityModel.Topics
            {
                Id = topicIdOfUser,
                UserId = Guid.Parse(currentUserId),
                Name = "Topic 1",
                TopicKeyWords = new List<TopicKeyWords>(),
                TopicObjects = new List<TopicObjects>(),
                TopicSettings = new List<TopicSettings>()
            }
        },
        new SLMS.Entity.EntityModel.Posts
        {
            Id = Guid.NewGuid(),
            Title = "Post 2",
            IsActive = true,
            PublishDate = DateTime.Now,
            Object = new SLMS.Entity.EntityModel.Objects { Id = Guid.NewGuid(), Name = "Object 2" },
            TopicId = topicIdOfUser,
            Topic = new SLMS.Entity.EntityModel.Topics
            {
                Id = topicIdOfUser,
                UserId = Guid.Parse(currentUserId),
                Name = "Topic 2",
                TopicKeyWords = new List<TopicKeyWords>(),
                TopicObjects = new List<TopicObjects>(),
                TopicSettings = new List<TopicSettings>()
            }
        }
    }.AsQueryable();

            var mockPosts = posts.BuildMock().AsQueryable();
            _unitOfWorkMock.Setup(u => u.Post.GetQueryable()).Returns(mockPosts);

            var request = new GetPostsPaginationCommand
            {
                PageIndex = 1,
                PageSize = 10
            };

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(2, result.Count);
            Assert.AreEqual(2, result.TotalCount);
            Assert.AreEqual(1, result.PageIndex);
            Assert.AreEqual(1, result.TotalPages);
            Assert.IsTrue(result.Items.All(x => !string.IsNullOrEmpty(x.Title)));
        }

        [Test]
        public async Task Handle_WithNoMatchingData_ReturnsEmptyList()
        {
            // Arrange
            var userId = _handler.GetType()
            .GetField("_httpContext", BindingFlags.NonPublic | BindingFlags.Instance)
            ?.GetValue(_handler) as IHttpContextAccessor
            ?? throw new Exception("HttpContextAccessor not found");

            var currentUserId = userId.HttpContext.User.FindFirst("userId")!.Value;
            var topicIdOfUser = _unitOfWorkMock.Object.Topic.GetQueryable().First().Id;

            var posts = new List<SLMS.Entity.EntityModel.Posts>
    {
        new SLMS.Entity.EntityModel.Posts
        {
            Id = Guid.NewGuid(),
            Title = "News about Economy",
            IsActive = true,
            PublishDate = DateTime.Now.AddDays(-1),
            ReactionCount = 5,
            Object = new SLMS.Entity.EntityModel.Objects { Id = Guid.NewGuid(), Name = "Object 1" },
            TopicId = topicIdOfUser, // phải khớp với topic của user
            Topic = new SLMS.Entity.EntityModel.Topics
            {
                Id = topicIdOfUser,
                UserId = Guid.Parse(currentUserId),
                Name = "Topic 1",
                TopicKeyWords = new List<TopicKeyWords>(),
                TopicObjects = new List<TopicObjects>(),
                TopicSettings = new List<TopicSettings>()
            }
        }
            };

            var mockPosts = posts.BuildMock().AsQueryable();
            _unitOfWorkMock.Setup(u => u.Post.GetQueryable()).Returns(mockPosts);

            var request = new GetPostsPaginationCommand
            {
                PageIndex = 1,
                PageSize = 10,
                SearchTitle = "nonexistent"
            };

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            Assert.AreEqual(0, result.Count);
            Assert.IsEmpty(result.Items);
        }
        [Test]
        public async Task Handle_ShouldReturn500_WhenExceptionIsThrown()
        {
            var userId = _handler.GetType()
                .GetField("_httpContext", BindingFlags.NonPublic | BindingFlags.Instance)
                ?.GetValue(_handler) as IHttpContextAccessor
                ?? throw new Exception("HttpContextAccessor not found");

            var currentUserId = userId.HttpContext.User.FindFirst("userId")!.Value;
            var topicIdOfUser = _unitOfWorkMock.Object.Topic.GetQueryable().First().Id;

            var posts = new List<SLMS.Entity.EntityModel.Posts>
    {
        new SLMS.Entity.EntityModel.Posts
        {
            Id = Guid.NewGuid(),
            Title = "Post 1",
            IsActive = true,
            PublishDate = DateTime.Now,
            Object = new SLMS.Entity.EntityModel.Objects { Id = Guid.NewGuid(), Name = "Object 1" },
            TopicId = topicIdOfUser, // phải khớp với topic của user
            Topic = new SLMS.Entity.EntityModel.Topics
            {
                Id = topicIdOfUser,
                UserId = Guid.Parse(currentUserId),
                Name = "Topic 1",
                TopicKeyWords = new List<TopicKeyWords>(),
                TopicObjects = new List<TopicObjects>(),
                TopicSettings = new List<TopicSettings>()
            }
        },
        new SLMS.Entity.EntityModel.Posts
        {
            Id = Guid.NewGuid(),
            Title = "Post 2",
            IsActive = true,
            PublishDate = DateTime.Now,
            Object = new SLMS.Entity.EntityModel.Objects { Id = Guid.NewGuid(), Name = "Object 2" },

            TopicId = topicIdOfUser,
            Topic = new SLMS.Entity.EntityModel.Topics
            {
                Id = topicIdOfUser,
                UserId = Guid.Parse(currentUserId),
                Name = "Topic 1"
            }
        }
    }.AsQueryable();
            var request = new GetPostsPaginationCommand
            {
                PageSize = 10,
                PageIndex = 1
            };
            // Khi gọi GetQueryable sẽ ném Exception
            _unitOfWorkMock
                .Setup(u => u.Post.GetQueryable())
                .Throws(new Exception("Có lỗi đã xảy ra khi lấy bài viết."));

            // Assert
            var ex = Assert.ThrowsAsync<Exception>(async () =>
                await _handler.Handle(request, CancellationToken.None)
            );
            Assert.That(ex!.Message, Is.EqualTo("Có lỗi đã xảy ra khi lấy bài viết."));
        }



        #region Helpers

        private static IMapper ConfigureMapper()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<SLMS.Entity.EntityModel.Objects, ObjectViewModel>()
                   .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                   .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                   .ForMember(dest => dest.Url, opt => opt.MapFrom(src => src.Url))
                   .ForMember(dest => dest.ObjectPlatform, opt => opt.MapFrom(src => src.ObjectPlatform))
                   .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type))
                   .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => src.CreatedDate))
                   .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive));

                cfg.CreateMap<SLMS.Entity.EntityModel.Topics, TopicViewModel>()
                   .ForMember(dest => dest.ObjectIds, opt => opt.MapFrom(src => src.TopicObjects.Select(to => to.ObjectId)))
                   .ForMember(dest => dest.KeywordsList, opt => opt.MapFrom(src => src.TopicKeyWords
                       .Select(kw => new TopicKeywordResponseViewModel
                       {
                           Id = kw.Id,
                           Keyword = kw.Keywords
                       })))
                   .ForMember(dest => dest.SettingsList, opt => opt.MapFrom(src => src.TopicSettings
                       .Select(s => new TopicSettingViewModel
                       {
                           CrawlTime = s.CrawlTime
                       })));
            });

            return config.CreateMapper();
        }

        private static Mock<IHttpContextAccessor> CreateMockHttpContextAccessor()
        {
            var userId = Guid.NewGuid().ToString();
            var claims = new List<Claim>
                {
                    new Claim("userId", userId)
                };

            var identity = new ClaimsIdentity(claims, "TestAuth");
            var principal = new ClaimsPrincipal(identity);
            var context = new DefaultHttpContext
            {
                User = principal
            };
            var accessorMock = new Mock<IHttpContextAccessor>();
            accessorMock.Setup(a => a.HttpContext).Returns(context);
            return accessorMock;
        }

        #endregion
    }
}
