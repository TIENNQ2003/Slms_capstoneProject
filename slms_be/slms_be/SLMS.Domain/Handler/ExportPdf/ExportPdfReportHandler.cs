using DinkToPdf;
using DinkToPdf.Contracts;
using MediatR;
using SLMS.Domain.Command.ExportPdf;
using System.Threading;
using System.Threading.Tasks;


namespace SLMS.Domain.Handler.ExportPdf
{
    public class ExportPdfReportHandler : IRequestHandler<ExportPdfCommand, byte[]>
    {
        private readonly IConverter _pdfConverter;

        public ExportPdfReportHandler(IConverter pdfConverter)
        {
            _pdfConverter = pdfConverter;
        }

        public Task<byte[]> Handle(ExportPdfCommand request, CancellationToken cancellationToken)
        {
            var pdfDocument = new HtmlToPdfDocument
            {
                GlobalSettings = new GlobalSettings
                {
                    PaperSize = PaperKind.A4,
                    Orientation = Orientation.Portrait,
                    Margins = new MarginSettings { Top = 10, Bottom = 10 }
                }
            };

            pdfDocument.Objects.Add(new ObjectSettings
            {
                HtmlContent = request.HtmlContent,
                WebSettings = new WebSettings
                {
                    DefaultEncoding = "utf-8"
                }
            });

            var result = _pdfConverter.Convert(pdfDocument);
            return Task.FromResult(result);


            //PdfDocument document = PdfGenerator.GeneratePdf(
            //     request.HtmlContent,
            //     PdfSharp.PageSize.A4
            // );

            //  using (MemoryStream stream = new MemoryStream())
            //  {
            //      document.Save(stream, false);
            //      return Task.FromResult(stream.ToArray());
            //  }
        }
    }
}