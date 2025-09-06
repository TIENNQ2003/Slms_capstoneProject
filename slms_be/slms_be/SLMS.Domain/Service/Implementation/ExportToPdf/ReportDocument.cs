using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Service.Implementation.ExportToPdf
{
    public class ReportDocument :  IDocument
    {
        private readonly List<string> _base64Charts;

        public ReportDocument(List<string> base64Charts)
        {
            _base64Charts = base64Charts;
        }

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Margin(20);
                page.Header().Text("Social Listening Report").FontSize(20).Bold().FontColor("#166fe5");

                page.Content().Column(col =>
                {
                    foreach (var chartBase64 in _base64Charts)
                    {
                        var imageBytes = Convert.FromBase64String(chartBase64);
                        using var ms = new MemoryStream(imageBytes);

                        col.Item().PaddingBottom(20).Image(ms, ImageScaling.FitWidth);
                    }
                });

                page.Footer().AlignCenter().Text(text =>
                {
                    text.Span("Trang ").FontSize(10);
                    text.CurrentPageNumber().FontSize(10);
                });
            });
        }
    }
}
