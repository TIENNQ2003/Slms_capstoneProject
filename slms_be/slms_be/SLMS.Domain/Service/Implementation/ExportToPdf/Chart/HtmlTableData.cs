using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Service.Implementation.ExportToPdf.Chart
{
    public class HtmlTableData
    {
        public List<string> Headers { get; set; } = new();
        public List<List<string>> Rows { get; set; } = new();
    }

    public static class HtmlTableParser
    {
        public static HtmlTableData Parse(string html)
        {
            var result = new HtmlTableData();
            var htmlDoc = new HtmlDocument();
            htmlDoc.LoadHtml(html);

            // Parse headers
            var headers = htmlDoc.DocumentNode.SelectNodes("//thead/tr/th");
            if (headers != null)
            {
                result.Headers = headers.Select(h => h.InnerText.Trim()).ToList();
            }

            // Parse rows
            var rows = htmlDoc.DocumentNode.SelectNodes("//tbody/tr");
            if (rows != null)
            {
                foreach (var row in rows)
                {
                    var cells = row.SelectNodes("td");
                    if (cells != null)
                    {
                        var rowData = cells.Select(c => HtmlEntity.DeEntitize(c.InnerText.Trim())).ToList();
                        result.Rows.Add(rowData);
                    }
                }
            }

            return result;
        }
    }
}
