using SLMS.Domain.ViewModel.Statistics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Service.Interface.ExportToPdf.Chart
{
    public interface IChartGenerationService
    {
        Task<string> GeneratePostSentimentChartAsync(object sentimentData);

        Task<string> GenerateCommentSentimentSparklineAsync(List<SentimentWithPlatforms> sentiments);
        Task<string> GeneratePostsByDateChartAsync(List<DateWithPlatforms> postData);
        Task<string> GenerateInteractionChartAsync(List<DateInteractionWithPlatforms> interactionData);
        Task<string> GenerateWordCloudAsync(List<WorldCloudItemViewModel> words);
        //Task<string> GenerateCommentSentimentChartAsync(List<SentimentWithPlatforms> sentiments);
        Task<string> GeneratePostCommentBarChartAsync(List<DailyStatViewModel> dailyStats);

    }
}
