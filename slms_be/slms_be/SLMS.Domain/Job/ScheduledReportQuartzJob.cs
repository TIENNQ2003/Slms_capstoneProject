using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Quartz;
using Quartz.Impl.AdoJobStore.Common;
using SLMS.Domain.Command.ExportPdf;
using SLMS.Domain.Service.Interface.ExportToPdf;
using SLMS.Domain.Service.Interface.Report;
using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;
using SLMS.Data.DBContext;

namespace SLMS.Domain.Job
{
    public class ScheduledReportQuartzJob : IJob
    {
        private readonly ILogger<ScheduledReportQuartzJob> _logger;
        private readonly IGmailSenderService _gmailService;
        private readonly IServiceProvider _provider;
        private readonly IExportReportService _exportReportService;
        private readonly SLMSDBContext _dbContext;

        public ScheduledReportQuartzJob(
            ILogger<ScheduledReportQuartzJob> logger,
            IGmailSenderService gmailService,
           IServiceProvider provider,
            IExportReportService exportReportService,
          
            SLMSDBContext dbContext
            )
        {
            _logger = logger;
            _gmailService = gmailService;
            _provider = provider;
            _exportReportService = exportReportService;
           
            _dbContext = dbContext;

        }

        public async Task Execute(IJobExecutionContext context)
        {
            using var scope = _provider.CreateScope();

            var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
            //var dbContext = unitOfWork.DbContext;
            _logger.LogInformation("🚀 ScheduledReportQuartzJob executing...");


            var vietnamTimeZone = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");

            var vietnameTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, vietnamTimeZone);

            var today = vietnameTime.Date;

            var receivers = await unitOfWork.ReportReceiver.GetQueryable(r => r.IsActive).ToListAsync();

            foreach (var receiver in receivers)
            {
                try
                {
                    var email = receiver.Email;


                    // Daily
                    if (receiver.DailyEnabled && vietnameTime.Hour == 7)
                    //if (receiver.DailyEnabled)
                    {

                        await SendReportsToUserAsync(
                           _dbContext,
                           receiver,
                           "daily",
                          today,
                          today);

                    }

                    // Weekly (Monday 2AM)
                    if (receiver.WeeklyEnabled && vietnameTime.DayOfWeek == DayOfWeek.Monday && vietnameTime.Hour == 7)
                    {
                        var weekStart = today.AddDays(-7);
                        var weekEnd = today.AddTicks(-1);
                        await SendReportsToUserAsync(
                            _dbContext,
                            receiver,
                            "weekly",
                            weekStart,
                            weekEnd);
                    }

                    // TODO: Crisis Alert logic
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"❌ Failed to send report to {receiver.Email}");
                }
            }
        }

        private async Task SendReportsToUserAsync(
            DbContext dbContext,
            ReportReceiver receiver,
            string type,
            DateTime fromDate,
            DateTime toDate)
        {
            var userId = receiver.UserId;

            var checkfromDate = receiver.FromDate ?? fromDate.AddDays(-7);

            var checkToDate = receiver.ToDate ?? toDate;

            var topicsQuery = dbContext.Set<Topics>()
                    .Where(t => t.UserId == userId)
                    .OrderByDescending(t => t.LastCrawlDate);

            List<Guid> topicIds;

            if (receiver.PreferredTopicId.HasValue)
            {
                // User chỉ muốn nhận báo cáo của 1 topic
                topicIds = await topicsQuery
                    .Where(t => t.Id == receiver.PreferredTopicId.Value)
                    .Select(t => t.Id)
                    .ToListAsync();
            }
            else
            {
                // Lấy tối đa 5 topic mới nhất
                topicIds = await topicsQuery
                    .Take(5)
                    .Select(t => t.Id)
                    .ToListAsync();
            }

            foreach (var topicId in topicIds)
            {
                try
                {
                    var query = new ExportReportQuery
                    {
                        TopicId = topicId,
                        FromDate = fromDate,
                        ToDate = toDate,
                        EnabledCharts = GetAllCharts()
                    };

                    var pdfBytes = await _exportReportService.GeneratePdfReportAsync(query);
                    await _gmailService.SendReportAsync(receiver.Email, type, pdfBytes);

                    _logger.LogInformation($"✅ Sent {type} report to {receiver.Email} for TopicId = {topicId}");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"❌ Failed to send {type} report to {receiver.Email} for TopicId = {topicId}");
                }
            }
        }

        private List<string> GetAllCharts()
        {
            return new List<string>
            {
                "PostSentiment",
                "PostByDate",
                "PostInteraction",
                "WordCloud",
                "CommentSentiment",
                "TotalPostComment",
                "PopularHasTag",
                "MostActiveUrl",
                "MostActiveWebUrl",
                "TopPostMentions"
            };
        }
    }

}
