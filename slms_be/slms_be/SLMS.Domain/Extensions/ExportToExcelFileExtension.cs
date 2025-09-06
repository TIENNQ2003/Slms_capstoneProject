using OfficeOpenXml;
using OfficeOpenXml.Table;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Extensions
{
    public static class ExportToExcelFileExtension
    {
        public static void AddSheetToExcelFile<T>(ExcelPackage excelPackage, List<T> dataList, string sheetName, string sectionTitle)
        {
            var workSheet = excelPackage.Workbook.Worksheets.Add(sheetName);

            // Tạo tiêu đề cho section
            workSheet.Cells[1, 1].Value = sectionTitle;
            workSheet.Cells[2, 1].LoadFromCollection(dataList, true, TableStyles.Medium9);
            // Đặt chiều rộng cột mặc định

            workSheet.DefaultColWidth = 20;
            //var properties = typeof(T).GetProperties();
            //int createdDateColumnIndex = Array.FindIndex(properties, p => p.Name == "CreatedDate") + 1; // +1 vì Excel 1-based

            //if (createdDateColumnIndex > 0)
            //{
            //    // 👉 Format lại toàn bộ cột CreatedDate (bắt đầu từ row 3 vì row 2 là header)
            //    var startRow = 3;
            //    var endRow = 2 + dataList.Count;

            //    for (int row = startRow; row <= endRow; row++)
            //    {
            //        var cell = workSheet.Cells[row, createdDateColumnIndex];
            //        cell.Style.Numberformat.Format = "yyyy-mm-dd hh:mm:ss";
            //    }
            //}
            var properties = typeof(T).GetProperties();
            int startRow = 3;
            int endRow = 2 + dataList.Count;

            for (int i = 0; i < properties.Length; i++)
            {
                var prop = properties[i];
                var colIndex = i + 1;

                // Nếu là DateTime hoặc DateTime?
                if (prop.PropertyType == typeof(DateTime) || prop.PropertyType == typeof(DateTime?))
                {
                    // Apply định dạng cho toàn bộ cột đó
                    for (int row = startRow; row <= endRow; row++)
                    {
                        var cell = workSheet.Cells[row, colIndex];
                        cell.Style.Numberformat.Format = "yyyy-mm-dd hh:mm:ss";
                    }
                }
            }
        }

        public static string SaveExcelFile(ExcelPackage excelPackage, string currentUser, string Title)
        {
            excelPackage.Workbook.Properties.Author = currentUser;
            excelPackage.Workbook.Properties.Title = Title;

            var stream = new MemoryStream();
            excelPackage.SaveAs(stream);
            stream.Position = 0;

            string excelName = $"Report-{DateTime.Now:yyyyMMddHHmmssfff}.xlsx";
            var path = Path.Combine(Path.GetTempPath(), excelName);

            using (var fileStream = new FileStream(path, FileMode.Create, FileAccess.Write))
            {
                stream.CopyTo(fileStream);
            }

            return excelName;
        }
    }
}
