using System;
using System.Threading.Tasks;
using MediatR;
using Moq;
using NUnit.Framework;
using FluentAssertions;
using SLMS.Domain.Command.Users;
using SLMS.Domain.Service.Implementation.Users;
using SLMS.Domain.Service.Interface.Users;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Users;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace SLMS.Domain.Test.Service.Users
{
    [TestFixture]
    public class UsersServiceTests
    {
        private Mock<IMediator> _mockMediator;
        private UsersService _service;

        [SetUp]
        public void Setup()
        {
            _mockMediator = new Mock<IMediator>();
            _service = new UsersService(_mockMediator.Object);
        }

        #region CreateUser Tests

        [Test]
        public async Task CreateUser_WithValidCommand_ShouldCallMediator()
        {
            // Arrange
            var command = new CreateUserCommand
            {
                Email = "test@example.com",
                Phone = "1234567890",
                FullName = "Test User",
                Address = "Test Address"
            };

            var expectedResponse = new ResponseViewModel
            {
                StatusCode = "200",
                Message = "User created successfully",
                Data = command
            };

            _mockMediator.Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _service.CreateUser(command);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(expectedResponse);

            _mockMediator.Verify(m => m.Send(command, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public async Task CreateUser_WhenMediatorThrowsException_ShouldPropagateException()
        {
            // Arrange
            var command = new CreateUserCommand
            {
                Email = "test@example.com",
                Phone = "1234567890",
                FullName = "Test User",
                Address = "Test Address"
            };

            var expectedException = new InvalidOperationException("Mediator error");
            _mockMediator.Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
                .ThrowsAsync(expectedException);

            // Act & Assert
            var action = async () => await _service.CreateUser(command);
            await action.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("Mediator error");
        }

        #endregion

        #region UpdateUser Tests

        [Test]
        public async Task UpdateUser_WithValidCommand_ShouldCallMediator()
        {
            // Arrange
            var command = new UpdateUserCommand
            {
                Id = Guid.NewGuid(),
                Email = "updated@example.com",
                Phone = "9876543210",
                FullName = "Updated User",
                Address = "Updated Address"
            };

            var expectedResponse = new ResponseViewModel
            {
                StatusCode = "200",
                Message = "User updated successfully",
                Data = command
            };

            _mockMediator.Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _service.UpdateUser(command);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(expectedResponse);

            _mockMediator.Verify(m => m.Send(command, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public async Task UpdateUser_WhenMediatorThrowsException_ShouldPropagateException()
        {
            // Arrange
            var command = new UpdateUserCommand
            {
                Id = Guid.NewGuid(),
                Email = "updated@example.com",
                Phone = "9876543210",
                FullName = "Updated User",
                Address = "Updated Address"
            };

            var expectedException = new InvalidOperationException("Mediator error");
            _mockMediator.Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
                .ThrowsAsync(expectedException);

            // Act & Assert
            var action = async () => await _service.UpdateUser(command);
            await action.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("Mediator error");
        }

        #endregion

        #region DeleteUser Tests

        [Test]
        public async Task DeleteUser_WithValidCommand_ShouldCallMediator()
        {
            // Arrange
            var command = new DeleteUserCommand
            {
                Id = Guid.NewGuid()
            };

            var expectedResponse = new ResponseViewModel
            {
                StatusCode = "200",
                Message = "User deleted successfully",
                Data = command
            };

            _mockMediator.Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _service.DeleteUser(command);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(expectedResponse);

            _mockMediator.Verify(m => m.Send(command, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public async Task DeleteUser_WhenMediatorThrowsException_ShouldPropagateException()
        {
            // Arrange
            var command = new DeleteUserCommand
            {
                Id = Guid.NewGuid()
            };

            var expectedException = new InvalidOperationException("Mediator error");
            _mockMediator.Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
                .ThrowsAsync(expectedException);

            // Act & Assert
            var action = async () => await _service.DeleteUser(command);
            await action.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("Mediator error");
        }

        #endregion

        #region ListingUsers Tests

        [Test]
        public async Task ListingUsers_WithValidCommand_ShouldCallMediator()
        {
            // Arrange
            var command = new GetUsersPaginationCommand
            {
                PageIndex = 1,
                PageSize = 10
            };

            var expectedResponse = new PaginationSet<UserViewModel>
            {
                Items = new List<UserViewModel>
                {
                    new UserViewModel { Id = Guid.NewGuid(), FullName = "User 1" },
                    new UserViewModel { Id = Guid.NewGuid(), FullName = "User 2" }
                },
                PageIndex = 1,
                TotalCount = 2,
                TotalPages = 1
            };

            _mockMediator.Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _service.ListingUsers(command);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(expectedResponse);

            _mockMediator.Verify(m => m.Send(command, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public async Task ListingUsers_WhenMediatorThrowsException_ShouldPropagateException()
        {
            // Arrange
            var command = new GetUsersPaginationCommand
            {
                PageIndex = 1,
                PageSize = 10
            };

            var expectedException = new Exception("Mediator error");
            _mockMediator.Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
                .ThrowsAsync(expectedException);

            // Act & Assert
            var action = async () => await _service.ListingUsers(command);
            await action.Should().ThrowAsync<ArgumentException>()
                .WithMessage(expectedException.ToString());
        }

        [Test]
        public async Task ListingUsers_WithEmptyResult_ShouldReturnEmptyPaginationSet()
        {
            // Arrange
            var command = new GetUsersPaginationCommand
            {
                PageIndex = 1,
                PageSize = 10
            };

            var expectedResponse = new PaginationSet<UserViewModel>
            {
                Items = new List<UserViewModel>(),
                PageIndex = 1,
                TotalCount = 0,
                TotalPages = 0
            };

            _mockMediator.Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _service.ListingUsers(command);

            // Assert
            result.Should().NotBeNull();
            result.Items.Should().BeEmpty();
            result.TotalCount.Should().Be(0);
            result.TotalPages.Should().Be(0);
        }

        #endregion

        #region GetUserById Tests

        [Test]
        public async Task GetUserById_WithValidCommand_ShouldCallMediator()
        {
            // Arrange
            var command = new GetUserByUserIdCommand
            {
                Id = Guid.NewGuid()
            };

            var expectedResponse = new ResponseViewModel
            {
                StatusCode = "200",
                Message = "User retrieved successfully",
                Data = new UserViewModel
                {
                    Id = command.Id,
                    FullName = "Test User",
                    Email = "test@example.com"
                }
            };

            _mockMediator.Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _service.GetUserById(command);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(expectedResponse);

            _mockMediator.Verify(m => m.Send(command, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public async Task GetUserById_WhenMediatorThrowsException_ShouldPropagateException()
        {
            // Arrange
            var command = new GetUserByUserIdCommand
            {
                Id = Guid.NewGuid()
            };

            var expectedException = new InvalidOperationException("Mediator error");
            _mockMediator.Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
                .ThrowsAsync(expectedException);

            // Act & Assert
            var action = async () => await _service.GetUserById(command);
            await action.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("Mediator error");
        }

        #endregion

        #region ResetPassword Tests

        [Test]
        public async Task ResetPassword_WithValidCommand_ShouldCallMediator()
        {
            // Arrange
            var command = new ResetPasswordCommand
            {
                Id = Guid.NewGuid(),
            };

            var expectedResponse = new ResponseViewModel
            {
                StatusCode = "200",
                Message = "Password reset successfully",
                Data = command
            };

            _mockMediator.Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _service.ResetPassword(command);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(expectedResponse);

            _mockMediator.Verify(m => m.Send(command, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public async Task ResetPassword_WhenMediatorThrowsException_ShouldPropagateException()
        {
            // Arrange
            var command = new ResetPasswordCommand
            {
                Id = Guid.NewGuid(),
            };

            var expectedException = new InvalidOperationException("Mediator error");
            _mockMediator.Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
                .ThrowsAsync(expectedException);

            // Act & Assert
            var action = async () => await _service.ResetPassword(command);
            await action.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("Mediator error");
        }

        #endregion

        #region Edge Cases

        /*
        [Test]
        public async Task AllMethods_WithNullCommands_ShouldHandleGracefully()
        {
            // Arrange
            CreateUserCommand createCommand = null!;
            UpdateUserCommand updateCommand = null!;
            DeleteUserCommand deleteCommand = null!;
            GetUsersPaginationCommand listCommand = null!;
            GetUserByUserIdCommand getCommand = null!;
            ResetPasswordCommand resetCommand = null!;

            // Act & Assert
            var createAction = async () => await _service.CreateUser(createCommand);
            await createAction.Should().ThrowAsync<ArgumentNullException>();

            var updateAction = async () => await _service.UpdateUser(updateCommand);
            await updateAction.Should().ThrowAsync<ArgumentNullException>();

            var deleteAction = async () => await _service.DeleteUser(deleteCommand);
            await deleteAction.Should().ThrowAsync<ArgumentNullException>();

            var listAction = async () => await _service.ListingUsers(listCommand);
            await listAction.Should().ThrowAsync<ArgumentNullException>();

            var getAction = async () => await _service.GetUserById(getCommand);
            await getAction.Should().ThrowAsync<ArgumentNullException>();

            var resetAction = async () => await _service.ResetPassword(resetCommand);
            await resetAction.Should().ThrowAsync<ArgumentNullException>();
        }

        [Test]
        public async Task AllMethods_WithCancellationToken_ShouldPassToMediator()
        {
            // Arrange
            using var cts = new CancellationTokenSource();
            var cancellationToken = cts.Token;

            var createCommand = new CreateUserCommand
            {
                Email = "test@example.com",
                Phone = "1234567890",
                FullName = "Test User"
            };

            var expectedResponse = new ResponseViewModel
            {
                StatusCode = "200",
                Message = "Success"
            };

            _mockMediator.Setup(m => m.Send(It.IsAny<CreateUserCommand>(), cancellationToken))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _service.CreateUser(createCommand);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(expectedResponse);
            _mockMediator.Verify(m => m.Send(createCommand, cancellationToken), Times.Once);
        }

        #endregion

        #region Concurrent Operations

        [Test]
        public async Task MultipleOperations_ShouldHandleConcurrently()
        {
            // Arrange
            var commands = Enumerable.Range(0, 5).Select(i => new CreateUserCommand
            {
                Email = $"user{i}@example.com",
                Phone = $"123456789{i}",
                FullName = $"User {i}"
            }).ToList();

            var expectedResponse = new ResponseViewModel
            {
                StatusCode = "200",
                Message = "Success"
            };

            _mockMediator.Setup(m => m.Send(It.IsAny<CreateUserCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var tasks = commands.Select(cmd => _service.CreateUser(cmd)).ToList();
            var results = await Task.WhenAll(tasks);

            // Assert
            results.Should().HaveCount(5);
            results.Should().AllSatisfy(r => r.Should().BeEquivalentTo(expectedResponse));

            _mockMediator.Verify(m => m.Send(It.IsAny<CreateUserCommand>(), It.IsAny<CancellationToken>()), Times.Exactly(5));
        }
        */
        #endregion
        
    }
} 