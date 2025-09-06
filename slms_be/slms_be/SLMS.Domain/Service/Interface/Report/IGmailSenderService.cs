using Microsoft.AspNetCore.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Service.Interface.Report
{
    public interface IGmailSenderService
    {
        //Task InitializeAsync(IWebHostEnvironment env);
        Task SendEmailAsync(string to, string subject, string body);
        Task SendEmailHtmlAsync(string to, string subject, string body);
        Task SendReportAsync(string to, string type, byte[] pdfBytes);
        Task SendNegativeSentimentEmailAsync(dynamic alertData, string userEmail, string fullName);
    }
}
