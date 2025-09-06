using MediatR;
using Microsoft.AspNetCore.Http;
using OfficeOpenXml;
using SLMS.Domain.Command.ExportToExcel;
using SLMS.Domain.Command.Objects;
using SLMS.Domain.Extensions;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Objects;
using SLMS.Domain.ViewModel.Posts;
using SLMS.Domain.ViewModel.Topics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.ExportToExcel
{
    public class ExportToExcelHandler :ExportToExcelBaseHandler, IRequestHandler<ExportToExcelCommand, ResponseViewModel>
    {
        public ExportToExcelHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext) : base(unitOfWork, httpContext)
        {
        }

        public async Task<ResponseViewModel> Handle(ExportToExcelCommand request, CancellationToken cancellationToken)
        {
            try
            {
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                using var excelPackage = new ExcelPackage();
                var currentUser = GetCurrentUserId();
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };
                switch (request.TargetType)
                {
                    case ExportType.ObjectList:
                        //var objectList = request.ListToExport?.Cast<ObjectViewModel>().ToList(); // Ép kiểu an toàn
                        var objectList = request.ListToExport
                            .Select(o => JsonSerializer.Deserialize<ObjectViewModel>(o.ToString(), options))
                            .Where(o => !string.IsNullOrWhiteSpace(o?.Name) && !string.IsNullOrWhiteSpace(o?.Url))
                            .ToList();
                        if (!objectList.Any())
                            throw new Exception("Dữ liệu không phù hợp để export ObjectList.");
                        ExportToExcelFileExtension.AddSheetToExcelFile(excelPackage, objectList, request.Title, request.Title);
                        break;

                    case ExportType.TopicList:
                        var topicList = request.ListToExport
                            .Select(o => JsonSerializer.Deserialize<TopicViewModel>(o.ToString(), options))
                            .ToList();
                        ExportToExcelFileExtension.AddSheetToExcelFile(excelPackage, topicList, request.Title, request.Title);
                        break;
                    case ExportType.PostList:
                        var postList = request.ListToExport
                            .Select(o => JsonSerializer.Deserialize<PostViewModel>(o.ToString(), options))
                             .Where(p => p != null && p.TopicId != Guid.Empty)
                            .ToList();
                        if (!postList.Any())
                            throw new Exception("Dữ liệu không phù hợp để export postList.");
                        var postListToExport = postList.Select((x, index) => new PostToExportExcelViewModel
                        {
                            STT = index + 1,
                            Title = x.Title,
                            ObjectName = x.Object?.Name,
                            TopicName = x.Topic?.Name,
                            Content = x.Content,
                            ReactionCount = x.ReactionCount,
                            ReactionDetail = x.ReactionDetail,
                            OriginUrl = x.OriginUrl,
                            SentimentType = x.SentimentType,
                            PostPlatform = x.PostPlatform,
                            MediaEffectType = x.MediaEffectType,
                            MediaCrisisType = x.MediaCrisisType,
                            ReshareCount = x.ReshareCount,
                            CommentCount = x.CommentCount,
                            ViewCount = x.ViewCount,
                            PublishDate = x.PublishDate
                        }).ToList();
                        ExportToExcelFileExtension.AddSheetToExcelFile(excelPackage, postListToExport, request.Title, request.Title);
                        break;

                    default:
                        throw new Exception("TargetType không được hỗ trợ.");
                }                string fileName = ExportToExcelFileExtension.SaveExcelFile(excelPackage, currentUser, "Export Report");

                return new ResponseViewModel
                {
                    StatusCode = "200",
                    Message = "Export thành công.",
                    Data = fileName
                };
            }
            catch (Exception ex)
            {
                return new ResponseViewModel
                {
                    StatusCode = "500",
                    Message = $"Lỗi khi export: {ex.Message}",
                    Data = null
                };
            }
        }
    }
}
