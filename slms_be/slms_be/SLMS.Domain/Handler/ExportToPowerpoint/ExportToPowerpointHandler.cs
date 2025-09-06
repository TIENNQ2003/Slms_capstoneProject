using MediatR;
using Microsoft.AspNetCore.Http;
using SLMS.Domain.Command.ExportToExcel;
using SLMS.Domain.Command.ExportToPowerpoint;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.ExportToPowerpoint
{
    using System.Text.RegularExpressions;
    using DocumentFormat.OpenXml.Packaging;
    using DocumentFormat.OpenXml.Presentation;
    using SLMS.Domain.Helper.ConvertMainColor;
    using A = DocumentFormat.OpenXml.Drawing;

    public class ExportToPowerpointHandler : ExportToPowerpointBaseHandler, IRequestHandler<ExportToPowerPointCommand, ResponseViewModel>
    {
        private const string TemplatePath = "Assets/Templates/slms_general_report.pptx";
        private const int MaxFileSizeInBytes = 2 * 1024 * 1024; // 2MB
        private static readonly string[] AllowedImageTypes = { "jpg", "jpeg", "png" };

        public ExportToPowerpointHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext)
            : base(unitOfWork, httpContext) { }

        public async Task<ResponseViewModel> Handle(ExportToPowerPointCommand request, CancellationToken cancellationToken)
        {
            try
            {
                // Validate logo file if provided
                if (!string.IsNullOrWhiteSpace(request.LogoBase64))
                {
                    var validationResult = ValidateBase64Image(request.LogoBase64);
                    if (!validationResult.IsValid)
                    {
                        return new ResponseViewModel
                        {
                            StatusCode = "400",
                            Message = validationResult.ErrorMessage,
                            Data = null
                        };
                    }
                }

                // Validate hex color if provided
                if (!string.IsNullOrWhiteSpace(request.MainColorHex))
                {
                    var hexValidationResult = ValidateHexColor(request.MainColorHex);
                    if (!hexValidationResult.IsValid)
                    {
                        return new ResponseViewModel
                        {
                            StatusCode = "400",
                            Message = hexValidationResult.ErrorMessage,
                            Data = null
                        };
                    }
                }

                var exportPath = Path.Combine(Path.GetTempPath(), $"export_{Guid.NewGuid()}.pptx");
                File.Copy(TemplatePath, exportPath, true);
                using (var presentation = PresentationDocument.Open(exportPath, true))
                {
                    var replacements = new Dictionary<string, string>
                    {
                        { "[UserName]", request.UserName },
                        { "[TopicName]", request.TopicName },
                        { "[FromDate]", request.FromDate.ToString("dd/MM/yyyy") },
                        { "[ToDate]", request.ToDate.ToString("dd/MM/yyyy") },
                        { "[NowDate]", request.NowDate.ToString("dd/MM/yyyy") },
                        { "[PostCount]", request.PostCount.ToString() },
                        { "[CommentCount]", request.CommentCount.ToString() },
                        { "[ReactionCount]", request.ReactionCount.ToString() }
                    };
                    ReplaceTextPlaceholders(presentation, replacements);

                    var hexColor = request.MainColorHex;
                    if (!request.IsTopic)
                    {
                        RemoveShapeByAltText(presentation, "Chuyên đề: ");
                        RemoveShapeByAltText(presentation, "[TopicName]");
                    }

                    if (string.IsNullOrWhiteSpace(hexColor) && request.MainColorEnum.HasValue)
                    {
                        hexColor = ConvertMainColor.ToHex(request.MainColorEnum.Value);
                    }
                    if (!string.IsNullOrWhiteSpace(hexColor))
                    {
                        ReplaceMainColor(presentation, "#FFFDF9", hexColor); // màu trong shape
                        ReplaceSlideBackgroundColor(presentation, hexColor); // màu background
                    }

                    if (!string.IsNullOrWhiteSpace(request.LogoBase64))
                    {
                        ReplaceImage(presentation, "logo-placeholder", request.LogoBase64);
                    }

                    if (request.Charts is not null)
                    {
                        foreach (var chart in request.Charts)
                        {
                            ReplaceImage(presentation, chart.PlaceholderAltText, chart.Base64);
                        }
                    }

                    presentation.Save();
                }
                var fileBytes = await File.ReadAllBytesAsync(exportPath, cancellationToken);

                return new ResponseViewModel
                {
                    StatusCode = "200",
                    Message = "Xuất PowerPoint thành công",
                    Data = fileBytes
                };
            }
            catch (Exception ex)
            {
                return new ResponseViewModel
                {
                    StatusCode = "500",
                    Message = $"Có lỗi đã xảy ra khi xuất tập tin PowerPoint.",
                    Data = ex.Message
                };
            }
        }

        private (bool IsValid, string ErrorMessage) ValidateHexColor(string hexColor)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(hexColor))
                {
                    return (false, "Mã màu không được để trống.");
                }

                // Remove # if present
                var cleanHex = hexColor.Trim().Replace("#", "");

                // Check if it's exactly 6 characters
                if (cleanHex.Length != 6)
                {
                    return (false, "Mã màu HEX phải có đúng 6 ký tự (ví dụ: #FF0000 hoặc FF0000).");
                }

                // Check if all characters are valid hex characters (0-9, A-F, a-f)
                if (!Regex.IsMatch(cleanHex, @"^[0-9A-Fa-f]{6}$"))
                {
                    return (false, "Mã màu HEX không hợp lệ. Chỉ được sử dụng ký tự 0-9 và A-F.");
                }

                return (true, string.Empty);
            }
            catch (Exception)
            {
                return (false, "Mã màu HEX không hợp lệ.");
            }
        }

        private (bool IsValid, string ErrorMessage) ValidateBase64Image(string base64String)
        {
            try
            {
                // Extract base64 data and get file info
                var match = Regex.Match(base64String, @"^data:image\/([a-zA-Z]+);base64,(.*)");
                if (!match.Success)
                {
                    return (false, "Định dạng file không hợp lệ. Chỉ hỗ trợ file JPG và PNG.");
                }

                var fileExtension = match.Groups[1].Value.ToLower();
                var base64Data = match.Groups[2].Value;

                // Validate file type
                if (!AllowedImageTypes.Contains(fileExtension))
                {
                    return (false, "Định dạng file không được hỗ trợ. Chỉ hỗ trợ file JPG và PNG.");
                }

                // Convert base64 to bytes and check file size
                var imageBytes = Convert.FromBase64String(base64Data);
                if (imageBytes.Length > MaxFileSizeInBytes)
                {
                    var fileSizeInMB = Math.Round((double)imageBytes.Length / (1024 * 1024), 2);
                    return (false, $"Kích thước file ({fileSizeInMB}MB) vượt quá giới hạn cho phép (2MB).");
                }

                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, "File không hợp lệ hoặc bị lỗi.");
            }
        }

        private void ReplaceImage(PresentationDocument presentation, string altText, string base64Image)
        {
            var imageBytes = Convert.FromBase64String(Regex.Replace(base64Image, @"^data:image\/[a-zA-Z]+;base64,", ""));
            foreach (var slidePart in presentation.PresentationPart!.SlideParts)
            {
                var pic = slidePart.Slide.Descendants<Picture>().FirstOrDefault(p =>
                    p.NonVisualPictureProperties?.NonVisualDrawingProperties?.Description?.Value == altText);

                if (pic is null) continue;

                var blip = pic.BlipFill?.Blip;
                if (blip is null) continue;

                var embedId = blip.Embed.Value;
                var imagePart = (ImagePart)slidePart.GetPartById(embedId);

                using var stream = new MemoryStream(imageBytes);
                imagePart.FeedData(stream);
                break;
            }
        }

        private void ReplaceMainColor(PresentationDocument presentation, string fromHex, string toHex)
        {
            var fromVal = fromHex.Replace("#", "").ToUpper();
            var toVal = toHex.Replace("#", "").ToUpper();

            foreach (var slidePart in presentation.PresentationPart!.SlideParts)
            {
                var fills = slidePart.Slide.Descendants<A.SolidFill>();
                foreach (var fill in fills)
                {
                    var rgb = fill.RgbColorModelHex;
                    if (rgb != null && rgb.Val?.Value?.ToUpper() == fromVal)
                    {
                        rgb.Val.Value = toVal;
                    }
                }
            }
        }

        private void ReplaceSlideBackgroundColor(PresentationDocument presentation, string hexColor)
        {
            var rgbHex = hexColor.Replace("#", "").ToUpper();

            foreach (var slidePart in presentation.PresentationPart!.SlideParts)
            {
                var slide = slidePart.Slide;
                var bg = slide.CommonSlideData?.Background;

                if (bg == null)
                {
                    bg = new DocumentFormat.OpenXml.Presentation.Background();
                    slide.CommonSlideData.InsertAt(bg, 0);
                }

                var bgRef = bg.GetFirstChild<DocumentFormat.OpenXml.Presentation.BackgroundStyleReference>();
                if (bgRef != null)
                {
                    bg.RemoveChild(bgRef);
                }

                var solidFill = new A.SolidFill(
                    new A.RgbColorModelHex { Val = rgbHex }
                );

                bg.BackgroundProperties = new DocumentFormat.OpenXml.Presentation.BackgroundProperties(solidFill);
            }
        }

        private void ReplaceTextPlaceholders(PresentationDocument presentation, Dictionary<string, string> replacements)
        {
            foreach (var slidePart in presentation.PresentationPart.SlideParts)
            {
                foreach (var text in slidePart.Slide.Descendants<DocumentFormat.OpenXml.Drawing.Text>())
                {
                    foreach (var kvp in replacements)
                    {
                        if (text.Text.Contains(kvp.Key))
                        {
                            text.Text = text.Text.Replace(kvp.Key, kvp.Value);
                        }
                    }
                }
            }
        }

        private void RemoveShapeByAltText(PresentationDocument presentation, string altText)
        {
            var slideParts = presentation.PresentationPart?.SlideParts;
            if (slideParts == null) return;

            foreach (var slidePart in slideParts)
            {
                var shapesToRemove = slidePart.Slide.Descendants<DocumentFormat.OpenXml.Presentation.Shape>()
                    .Where(s => s.NonVisualShapeProperties?.NonVisualDrawingProperties?.Description?.Value == altText)
                    .ToList();

                foreach (var shape in shapesToRemove)
                {
                    shape.Remove();
                }
            }
        }
    }
}