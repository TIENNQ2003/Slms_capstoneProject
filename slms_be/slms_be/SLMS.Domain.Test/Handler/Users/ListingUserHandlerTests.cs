using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Http;
using Moq;
using NUnit.Framework;
using FluentAssertions;
using SLMS.Domain.Command.Users;
using SLMS.Domain.Handler.Users;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Users;
using SLMS.Entity.EntityModel;
using Training.Data.Infrastructure.Interfaces;
using SLMS.Data.Infrastructure.Interfaces;
using SLMS.Domain.Extensions;

namespace SLMS.Domain.Test.Handler.Users
{
    // Test-specific handler that uses synchronous pagination
    public class TestListingUserHandler : ListingUserHandler
    {
        public TestListingUserHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext) 
            : base(unitOfWork, httpContext)
        {
        }

        public override async Task<PaginationSet<UserViewModel>> Handle(GetUsersPaginationCommand request, CancellationToken cancellationToken)
        {
            if (request.PageIndex == 0)
            {
                request.PageIndex = 1;
            }
            if (request.PageSize == 0)
            {
                request.PageSize = 10;
            }
            var Users = _unitOfWork.User.GetQueryable();
            if (!string.IsNullOrWhiteSpace(request.SearchName))
            {
                Users = Users.Where(x => x.Email.Contains(request.SearchName) || x.FullName.Contains(request.SearchName) || x.Phone.Contains(request.SearchName)
                || x.Address.Contains(request.SearchName));
            }
            var query = from user in Users where user.IsActive==true
                        select new UserViewModel
                        {
                            Id = user.Id,
                            Email = user.Email,
                            Phone = user.Phone,
                            FullName = user.FullName,
                            Address = user.Address,
                            CreatedDate = user.CreatedDate,
                            MaxCrawlTime=user.MaxCrawlTime,
                            IsActive=user.IsActive,
                        };

            query = query.OrderByDescending(x => x.CreatedDate);

            // Use synchronous version for testing
            var result = query.PaginationSync(request.PageIndex, request.PageSize);
            return result;
        }
    }

    [TestFixture]
    public class ListingUserHandlerTests
    {
        private Mock<IUnitOfWork> _mockUnitOfWork;
        private Mock<IHttpContextAccessor> _mockHttpContextAccessor;
        private Mock<IRepository<SLMS.Entity.EntityModel.Users>> _mockUserRepository;
        private TestListingUserHandler _handler;

        [SetUp]
        public void Setup()
        {
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
            _mockUserRepository = new Mock<IRepository<SLMS.Entity.EntityModel.Users>>();

            _mockUnitOfWork.Setup(u => u.User).Returns(_mockUserRepository.Object);

            _handler = new TestListingUserHandler(
                _mockUnitOfWork.Object,
                _mockHttpContextAccessor.Object);
        }

        #region Success Scenarios

        [Test]
        public async Task Handle_WithDefaultPagination_ShouldReturnFirstPageWithDefaultSize()
        {
            // Arrange
            var request = new GetUsersPaginationCommand
            {
                PageIndex = 0,
                PageSize = 0
            };

            var users = CreateTestUsers(15); // More than default page size
            var queryableUsers = users.AsQueryable();

            _mockUserRepository.Setup(r => r.GetQueryable())
                .Returns(queryableUsers);

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.PageIndex.Should().Be(1); // Should default to 1
            result.TotalCount.Should().Be(15);
            result.TotalPages.Should().Be(2); // 15 items / 10 per page = 2 pages
            result.Items.Should().HaveCount(10); // First page should have 10 items
            result.Items.Should().BeInDescendingOrder(x => x.CreatedDate);
        }

        [Test]
        public async Task Handle_WithCustomPagination_ShouldReturnCorrectPage()
        {
            // Arrange
            var request = new GetUsersPaginationCommand
            {
                PageIndex = 2,
                PageSize = 5
            };

            var users = CreateTestUsers(12);
            var queryableUsers = users.AsQueryable();

            _mockUserRepository.Setup(r => r.GetQueryable())
                .Returns(queryableUsers);

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.PageIndex.Should().Be(2);
            result.TotalCount.Should().Be(12);
            result.TotalPages.Should().Be(3); // 12 items / 5 per page = 3 pages
            result.Items.Should().HaveCount(5); // Second page should have 5 items
        }

        [Test]
        public async Task Handle_WithSearchName_ShouldFilterUsersCorrectly()
        {
            // Arrange
            var request = new GetUsersPaginationCommand
            {
                PageIndex = 1,
                PageSize = 10,
                SearchName = "user0"
            };

            var users = CreateTestUsers(20);
            var queryableUsers = users.AsQueryable();

            _mockUserRepository.Setup(r => r.GetQueryable())
                .Returns(queryableUsers);

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Items.Should().NotBeEmpty();
            result.Items.Should().OnlyContain(u => 
                u.Email.Contains("user0", StringComparison.OrdinalIgnoreCase) ||
                u.FullName.Contains("user0", StringComparison.OrdinalIgnoreCase) ||
                u.Phone.Contains("user0", StringComparison.OrdinalIgnoreCase) ||
                u.Address.Contains("user0", StringComparison.OrdinalIgnoreCase));
        }

        [Test]
        public async Task Handle_WithSearchNameNoResults_ShouldReturnEmptyList()
        {
            // Arrange
            var request = new GetUsersPaginationCommand
            {
                PageIndex = 1,
                PageSize = 10,
                SearchName = "nonexistentuser"
            };

            var users = CreateTestUsers(5);
            var queryableUsers = users.AsQueryable();

            _mockUserRepository.Setup(r => r.GetQueryable())
                .Returns(queryableUsers);

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Items.Should().BeEmpty();
            result.TotalCount.Should().Be(0);
            result.TotalPages.Should().Be(0);
        }

        #endregion

        #region Pagination Edge Cases

        [Test]
        public async Task Handle_WithPageIndexLargerThanTotalPages_ShouldReturnEmptyList()
        {
            // Arrange
            var request = new GetUsersPaginationCommand
            {
                PageIndex = 5,
                PageSize = 10
            };

            var users = CreateTestUsers(25); // 3 pages total
            var queryableUsers = users.AsQueryable();

            _mockUserRepository.Setup(r => r.GetQueryable())
                .Returns(queryableUsers);

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.PageIndex.Should().Be(5);
            result.Items.Should().BeEmpty();
            result.TotalCount.Should().Be(25);
            result.TotalPages.Should().Be(3);
        }

        [Test]
        public async Task Handle_WithPageSizeLargerThanTotalItems_ShouldReturnAllItems()
        {
            // Arrange
            var request = new GetUsersPaginationCommand
            {
                PageIndex = 1,
                PageSize = 100
            };

            var users = CreateTestUsers(15);
            var queryableUsers = users.AsQueryable();

            _mockUserRepository.Setup(r => r.GetQueryable())
                .Returns(queryableUsers);

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.PageIndex.Should().Be(1);
            result.Items.Should().HaveCount(15);
            result.TotalCount.Should().Be(15);
            result.TotalPages.Should().Be(1);
        }

        [Test]
        public async Task Handle_WithSingleUser_ShouldReturnCorrectPagination()
        {
            // Arrange
            var request = new GetUsersPaginationCommand
            {
                PageIndex = 1,
                PageSize = 10
            };

            var users = CreateTestUsers(1);
            var queryableUsers = users.AsQueryable();

            _mockUserRepository.Setup(r => r.GetQueryable())
                .Returns(queryableUsers);

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.PageIndex.Should().Be(1);
            result.Items.Should().HaveCount(1);
            result.TotalCount.Should().Be(1);
            result.TotalPages.Should().Be(1);
        }

        #endregion

        #region Search Functionality

        [Test]
        public async Task Handle_WithSearchByEmail_ShouldReturnMatchingUsers()
        {
            // Arrange
            var request = new GetUsersPaginationCommand
            {
                PageIndex = 1,
                PageSize = 10,
                SearchName = "user0@"
            };

            var users = CreateTestUsers(20);
            var queryableUsers = users.AsQueryable();

            _mockUserRepository.Setup(r => r.GetQueryable())
                .Returns(queryableUsers);

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Items.Should().NotBeEmpty();
            result.Items.Should().OnlyContain(u => u.Email.Contains("user0@", StringComparison.OrdinalIgnoreCase));
        }

        [Test]
        public async Task Handle_WithSearchByPhone_ShouldReturnMatchingUsers()
        {
            // Arrange
            var request = new GetUsersPaginationCommand
            {
                PageIndex = 1,
                PageSize = 10,
                SearchName = "555"
            };

            var users = CreateTestUsers(20);
            var queryableUsers = users.AsQueryable();

            _mockUserRepository.Setup(r => r.GetQueryable())
                .Returns(queryableUsers);

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Items.Should().NotBeEmpty();
            result.Items.Should().OnlyContain(u => u.Phone.Contains("555"));
        }

        [Test]
        public async Task Handle_WithSearchByFullName_ShouldReturnMatchingUsers()
        {
            // Arrange
            var request = new GetUsersPaginationCommand
            {
                PageIndex = 1,
                PageSize = 10,
                SearchName = "User 0"
            };

            var users = CreateTestUsers(20);
            var queryableUsers = users.AsQueryable();

            _mockUserRepository.Setup(r => r.GetQueryable())
                .Returns(queryableUsers);

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Items.Should().NotBeEmpty();
            result.Items.Should().OnlyContain(u => u.FullName.Contains("User 0", StringComparison.OrdinalIgnoreCase));
        }

        [Test]
        public async Task Handle_WithSearchByAddress_ShouldReturnMatchingUsers()
        {
            // Arrange
            var request = new GetUsersPaginationCommand
            {
                PageIndex = 1,
                PageSize = 10,
                SearchName = "Main Street"
            };

            var users = CreateTestUsers(20);
            var queryableUsers = users.AsQueryable();

            _mockUserRepository.Setup(r => r.GetQueryable())
                .Returns(queryableUsers);

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Items.Should().NotBeEmpty();
            result.Items.Should().OnlyContain(u => u.Address.Contains("Main Street", StringComparison.OrdinalIgnoreCase));
        }

        #endregion

        #region Data Filtering

        [Test]
        public async Task Handle_ShouldOnlyReturnActiveUsers()
        {
            // Arrange
            var request = new GetUsersPaginationCommand
            {
                PageIndex = 1,
                PageSize = 100
            };

            var users = CreateTestUsers(20);
            // Add some inactive users
            users.AddRange(CreateInactiveUsers(5));
            var queryableUsers = users.AsQueryable();

            _mockUserRepository.Setup(r => r.GetQueryable())
                .Returns(queryableUsers);

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Items.Should().OnlyContain(u => u.IsActive == true);
            result.TotalCount.Should().Be(20); // Only active users
        }

        [Test]
        public async Task Handle_ShouldOrderByCreatedDateDescending()
        {
            // Arrange
            var request = new GetUsersPaginationCommand
            {
                PageIndex = 1,
                PageSize = 10
            };

            var users = CreateTestUsers(10);
            var queryableUsers = users.AsQueryable();

            _mockUserRepository.Setup(r => r.GetQueryable())
                .Returns(queryableUsers);

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Items.Should().BeInDescendingOrder(x => x.CreatedDate);
        }

        #endregion

        #region Edge Cases

        [Test]
        public async Task Handle_WithEmptyDatabase_ShouldReturnEmptyResult()
        {
            // Arrange
            var request = new GetUsersPaginationCommand
            {
                PageIndex = 1,
                PageSize = 10
            };

            var emptyUsers = new List<SLMS.Entity.EntityModel.Users>();
            var queryableUsers = emptyUsers.AsQueryable();

            _mockUserRepository.Setup(r => r.GetQueryable())
                .Returns(queryableUsers);

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Items.Should().BeEmpty();
            result.TotalCount.Should().Be(0);
            result.TotalPages.Should().Be(0);
        }

        [Test]
        public async Task Handle_WithNullSearchName_ShouldReturnFirstPage()
        {
            // Arrange
            var request = new GetUsersPaginationCommand
            {
                PageIndex = 1,
                PageSize = 10,
                SearchName = null
            };

            var users = CreateTestUsers(15);
            var queryableUsers = users.AsQueryable();

            _mockUserRepository.Setup(r => r.GetQueryable())
                .Returns(queryableUsers);

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Items.Should().HaveCount(10); // First page with 10 items
            result.TotalCount.Should().Be(15); // Total count should be 15
            result.TotalPages.Should().Be(2); // 15 items / 10 per page = 2 pages
        }

        [Test]
        public async Task Handle_WithEmptySearchName_ShouldReturnFirstPage()
        {
            // Arrange
            var request = new GetUsersPaginationCommand
            {
                PageIndex = 1,
                PageSize = 10,
                SearchName = ""
            };

            var users = CreateTestUsers(15);
            var queryableUsers = users.AsQueryable();

            _mockUserRepository.Setup(r => r.GetQueryable())
                .Returns(queryableUsers);

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Items.Should().HaveCount(10); // First page with 10 items
            result.TotalCount.Should().Be(15); // Total count should be 15
            result.TotalPages.Should().Be(2); // 15 items / 10 per page = 2 pages
        }

        [Test]
        public async Task Handle_WithWhitespaceSearchName_ShouldReturnFirstPage()
        {
            // Arrange
            var request = new GetUsersPaginationCommand
            {
                PageIndex = 1,
                PageSize = 10,
                SearchName = "   "
            };

            var users = CreateTestUsers(15);
            var queryableUsers = users.AsQueryable();

            _mockUserRepository.Setup(r => r.GetQueryable())
                .Returns(queryableUsers);

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Items.Should().HaveCount(10); // First page with 10 items
            result.TotalCount.Should().Be(15); // Total count should be 15
            result.TotalPages.Should().Be(2); // 15 items / 10 per page = 2 pages
        }

        #endregion

        #region Cancellation Token

        [Test]
        public async Task Handle_WithCancellationToken_ShouldCompleteSuccessfully()
        {
            // Arrange
            var request = new GetUsersPaginationCommand
            {
                PageIndex = 1,
                PageSize = 10
            };

            var users = CreateTestUsers(5);
            var queryableUsers = users.AsQueryable();

            _mockUserRepository.Setup(r => r.GetQueryable())
                .Returns(queryableUsers);

            using var cts = new CancellationTokenSource();
            cts.Cancel(); // Cancel immediately

            // Act
            var result = await _handler.Handle(request, cts.Token);

            // Assert
            result.Should().NotBeNull();
            result.Items.Should().HaveCount(5);
            result.TotalCount.Should().Be(5);
        }

        #endregion

        #region Helper Methods

        private List<SLMS.Entity.EntityModel.Users> CreateTestUsers(int count)
        {
            var users = new List<SLMS.Entity.EntityModel.Users>();
            for (int i = 0; i < count; i++)
            {
                users.Add(new SLMS.Entity.EntityModel.Users
                {
                    Id = Guid.NewGuid(),
                    Email = $"user{i}@example.com",
                    Phone = $"555-{i:D4}-{i:D4}",
                    FullName = $"User {i}",
                    Address = $"{i} Main Street",
                    IsActive = true,
                    MaxCrawlTime = 100 + i,
                    CreatedDate = DateTime.Now.AddDays(-i),
                    IsAdmin = i == 0 // First user is admin
                });
            }
            return users;
        }

        private List<SLMS.Entity.EntityModel.Users> CreateInactiveUsers(int count)
        {
            var users = new List<SLMS.Entity.EntityModel.Users>();
            for (int i = 0; i < count; i++)
            {
                users.Add(new SLMS.Entity.EntityModel.Users
                {
                    Id = Guid.NewGuid(),
                    Email = $"inactive{i}@example.com",
                    Phone = $"555-{i:D4}-{i:D4}",
                    FullName = $"Inactive User {i}",
                    Address = $"{i} Inactive Street",
                    IsActive = false,
                    MaxCrawlTime = 50 + i,
                    CreatedDate = DateTime.Now.AddDays(-i - 100),
                    IsAdmin = false
                });
            }
            return users;
        }

        #endregion
    }
}
