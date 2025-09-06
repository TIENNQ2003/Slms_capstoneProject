using MediatR;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using SLMS.Domain.Command.ExportPdf;
using SLMS.Domain.ViewModel;
using System.IO.Compression;
using Training.Data.Infrastructure.Interfaces;
namespace SLMS.Domain.Handler.ExportPdf
{
    public class ExportMediaCalculationHandler : IRequestHandler<ExportMediaCalculationCommand, byte[]>
    {
        public async Task<byte[]> Handle(ExportMediaCalculationCommand request, CancellationToken cancellationToken)
        {
            var zipFileName = "SLMS_Media_Calculation.zip";
            var zipPath = Path.Combine(Path.GetTempPath(), zipFileName);

            var effectPath = "Assets/Templates/Pdf/SLMS_Media_effect_calculation.pdf";
            var crisisPath = "Assets/Templates/Pdf/SLMS_Media_crisis_calculation.pdf";

            using (var archive = ZipFile.Open(zipPath, ZipArchiveMode.Create))
            {
                archive.CreateEntryFromFile(effectPath, "SLMS_Media_effect_calculation.pdf");
                archive.CreateEntryFromFile(crisisPath, "SLMS_Media_crisis_calculation.pdf");
            }

            var bytes = await File.ReadAllBytesAsync(zipPath);
            File.Delete(zipPath);
            return bytes;
        }
    }
}