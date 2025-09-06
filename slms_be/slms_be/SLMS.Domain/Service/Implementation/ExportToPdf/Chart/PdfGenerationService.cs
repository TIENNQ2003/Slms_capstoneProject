using CoreHtmlToImage;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SLMS.Domain.Command.Statistics;
using SLMS.Domain.Service.Interface.ExportToPdf.Chart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Service.Implementation.ExportToPdf.Chart
{
    public class PdfGenerationService : IPdfGenerationService
    {
        public byte[] GeneratePdfReport(DateTime fromDate, DateTime toDate, List<ChartData> charts)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(0);
                    page.DefaultTextStyle(x => x.FontSize(12).FontFamily(Fonts.Arial));

                    page.Content().Element(content => ComposeTitlePage(content, fromDate, toDate));
                });

                foreach (var chart in charts)
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4);
                        page.Margin(2, Unit.Centimetre);
                        page.DefaultTextStyle(x => x.FontSize(12).FontFamily(Fonts.Arial));

                        page.Header().Element(headerContainer => ComposeHeader(headerContainer, chart.Title));
                        page.Content().Element(contentContainer =>
                        {
                            if (chart.ChartType == "table")
                                ComposeTable(contentContainer, chart);
                            else if (chart.ChartType == "html")
                                ComposeHtml(contentContainer, chart);
                            else
                                ComposeChart(contentContainer, chart);
                        });
                    });
                }
            });

            using var stream = new MemoryStream();
            document.GeneratePdf(stream);
            return stream.ToArray();
        }

        private void ComposeTitlePage(IContainer container, DateTime fromDate, DateTime toDate)
        {
            container.Background(Colors.Grey.Lighten4).Padding(50).Column(column =>
            {
                column.Spacing(30);

                column.Item().Background(Colors.White).Padding(60).Border(1).BorderColor(Colors.Grey.Lighten2)
                    .Column(cardColumn =>
                    {
                        cardColumn.Spacing(25);

                        cardColumn.Item().AlignCenter().Text("📊")
                            .FontSize(60).FontColor(Colors.Blue.Medium);

                        cardColumn.Item().AlignCenter().Text("BÁO CÁO THỐNG KÊ")
                            .FontSize(36).Bold().FontColor(Colors.Blue.Darken3);

                        cardColumn.Item().AlignCenter().Text("Phân tích dữ liệu bài viết")
                            .FontSize(24).FontColor(Colors.Blue.Medium);

                        cardColumn.Item().Background(Colors.Grey.Lighten3).Padding(30)
                            .Border(1, Unit.Point).BorderColor(Colors.Blue.Medium).Column(timeColumn =>
                            {
                                timeColumn.Item().AlignCenter().Text("📅 Thời gian thu thập dữ liệu")
                                    .FontSize(18).Bold().FontColor(Colors.Grey.Darken2);

                                timeColumn.Item().PaddingVertical(15);

                                timeColumn.Item().Row(row =>
                                {
                                    row.RelativeItem().AlignCenter().Column(fromCol =>
                                    {
                                        fromCol.Item().AlignCenter().Text(fromDate.ToString("dd/MM/yyyy"))
                                            .FontSize(24).Bold().FontColor(Colors.Blue.Medium);
                                        fromCol.Item().AlignCenter().Text("Từ ngày").FontSize(10).FontColor(Colors.Grey.Darken1);
                                    });

                                    row.ConstantItem(50).AlignCenter().Text("→").FontSize(20).FontColor(Colors.Blue.Medium);

                                    row.RelativeItem().AlignCenter().Column(toCol =>
                                    {
                                        toCol.Item().AlignCenter().Text(toDate.ToString("dd/MM/yyyy"))
                                            .FontSize(24).Bold().FontColor(Colors.Blue.Medium);
                                        toCol.Item().AlignCenter().Text("Đến ngày").FontSize(10).FontColor(Colors.Grey.Darken1);
                                    });
                                });
                            });

                        cardColumn.Item().AlignCenter().Text($"Được tạo vào {DateTime.Now:dd/MM/yyyy HH:mm}")
                            .FontSize(10).FontColor(Colors.Grey.Darken1);
                    });
            });
        }

        private void ComposeHeader(IContainer container, string title)
        {
            container.Row(row =>
            {
                row.RelativeItem().Column(column =>
                {
                    column.Item().Text(title).FontSize(20).Bold().FontColor(Colors.Blue.Darken2);
                    column.Item().Text($"Ngày tạo: {DateTime.Now:dd/MM/yyyy}").FontSize(10).FontColor(Colors.Grey.Darken1);
                });
            });
        }

        private void ComposeChart(IContainer container, ChartData chart)
        {
            container.Column(column =>
            {
                column.Spacing(15);

                column.Item().Text(chart.Description)
                    .FontSize(14).FontColor(Colors.Grey.Darken2);

                if (!string.IsNullOrEmpty(chart.Image))
                {
                    try
                    {
                        var imageBytes = Convert.FromBase64String(chart.Image);
                        column.Item().AlignCenter().Image(imageBytes).FitArea();
                    }
                    catch
                    {
                        column.Item().Text("Không thể hiển thị biểu đồ")
                            .FontSize(12).FontColor(Colors.Red.Medium);
                    }
                }

                //column.Item().PaddingTop(20).Background(Colors.Grey.Lighten4).Padding(15)
                //    .Column(statsColumn =>
                //    {
                //        statsColumn.Item().Text("📈 Thông tin thống kê:")
                //            .FontSize(12).Bold().FontColor(Colors.Blue.Darken2);

                //        var statsText = chart.ChartType == "sentiment"
                //            ? "• Cảm xúc tích cực: Thể hiện mức độ hài lòng của người dùng\n• Cảm xúc tiêu cực: Cần được chú ý và cải thiện\n• Xu hướng: Quan sát sự thay đổi theo thời gian"
                //            : "• Lượt thích: Thể hiện sự quan tâm của người dùng\n• Lượt bình luận: Mức độ tương tác và thảo luận\n• Lượt chia sẻ: Khả năng lan truyền nội dung";

                //        statsColumn.Item().PaddingTop(5).Text(statsText)
                //            .FontSize(10).FontColor(Colors.Grey.Darken1);
                //    });

                column.Item().PaddingTop(15).Text("📝 Ghi chú: Dữ liệu được thu thập và xử lý tự động từ hệ thống SLMS.")
                    .FontSize(10).Italic().FontColor(Colors.Grey.Darken1);
            });
        }
            
        private void ComposeTable(IContainer container, ChartData chart)
        {
            container.Column(column =>
            {
                column.Spacing(10);
                column.Item().Text(chart.Description).FontSize(14);
            });
        }

        private void ComposeHtml(IContainer container, ChartData chart)
        {
            container.Column(column =>
            {
                column.Spacing(10);
                column.Item().Text(chart.Description).FontSize(14).Bold().FontColor(Colors.Blue.Medium);

                if (!string.IsNullOrWhiteSpace(chart.HtmlContent))
                {
                    

                    var converter = new HtmlConverter();

                    
                    byte[] imageBytes = converter.FromHtmlString(
                        chart.HtmlContent,
                        width: 800
                        
                    );

                    // Thêm ảnh vào PDF
                    column.Item().AlignCenter().Image(imageBytes).FitArea();
                }
                else
                {
                    column.Item().Text("Không có dữ liệu để hiển thị").Italic().FontColor(Colors.Grey.Darken1);
                }
            });

            static IContainer CellStyle(IContainer container)
            {
                return container.Padding(5).BorderBottom(1).BorderColor(Colors.Grey.Lighten2);
            }
        }

    }
}
