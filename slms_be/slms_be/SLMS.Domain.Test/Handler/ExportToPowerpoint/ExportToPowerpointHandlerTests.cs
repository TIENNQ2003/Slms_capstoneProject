using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using DocumentFormat.OpenXml.ExtendedProperties;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Presentation;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Http;
using Moq;
using NUnit.Framework;
using SLMS.Domain.Command.ExportToPowerpoint;
using SLMS.Domain.Handler.ExportToPowerpoint;
using SLMS.Domain.ViewModel;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Tests.Handler.ExportToPowerpoint
{
    [TestFixture]
    public class ExportToPowerpointHandlerTests
    {
        private ExportToPowerpointHandler _handler;
        private Mock<IUnitOfWork> _mockUnitOfWork;
        private Mock<IHttpContextAccessor> _mockHttpContext;

        [SetUp]
        public void Setup()
        {
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _mockHttpContext = new Mock<IHttpContextAccessor>();

            _handler = new ExportToPowerpointHandler(_mockUnitOfWork.Object, _mockHttpContext.Object);
        }

        [Test]
        public async Task Handle_ShouldExportPowerPoint_Success()
        {
            // Arrange
            var command = new ExportToPowerPointCommand
            {
                UserName = "Test User",
                TopicName = "Unit Test Topic",
                FromDate = DateTime.UtcNow.AddDays(-7),
                ToDate = DateTime.UtcNow,
                NowDate = DateTime.UtcNow,
                PostCount = 10,
                CommentCount = 20,
                ReactionCount = 30,
                IsTopic = true,
                MainColorEnum = MainColorType.White,
                MainColorHex = null,
                LogoBase64 = "",
                Charts = new List<ChartImageRequest>
                {
                     new ChartImageRequest
                    {
                    PlaceholderAltText = "general-chart-3",
                    Base64=""
                    }
                }
            };

            // Tạo thư mục chứa template nếu chưa có
            var mockUnitOfWork = new Mock<IUnitOfWork>();
            var mockHttpContext = new Mock<IHttpContextAccessor>();
            var handler = new ExportToPowerpointHandler(mockUnitOfWork.Object, mockHttpContext.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.StatusCode, Is.EqualTo("200"));
            Assert.That(result.Message, Does.Contain("thành công"));
            Assert.That(result.Data, Is.Not.Null.And.TypeOf<byte[]>());
        }


        [Test]
        public async Task Handle_ShouldReturnError_WhenTemplateMissing()
        {
            // Arrange
            var command = new ExportToPowerPointCommand
            {
                UserName = "Test User",
                TopicName = "Unit Test Topic",
                FromDate = DateTime.UtcNow.AddDays(-7),
                ToDate = DateTime.UtcNow,
                NowDate = DateTime.UtcNow,
                PostCount = 10,
                CommentCount = 20,
                ReactionCount = 30,
                IsTopic = true
            };

            // Delete template if it exists
            var templatePath = Path.Combine(Directory.GetCurrentDirectory(), "Assets/Templates/slms_general_report.pptx");
            if (File.Exists(templatePath))
            {
                File.Delete(templatePath);
            }

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.StatusCode, Is.EqualTo("500"));
            Assert.That(result.Message, Does.Contain("Có lỗi đã xảy ra khi xuất tập tin PowerPoint."));
        }
    }
}