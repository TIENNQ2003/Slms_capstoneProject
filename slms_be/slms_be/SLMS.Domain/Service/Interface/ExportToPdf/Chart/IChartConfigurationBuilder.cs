using SLMS.Domain.ViewModel.Statistics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Service.Interface.ExportToPdf.Chart
{
    public interface IChartConfigurationBuilder
    {
        object BuildSentimentChart(object sentimentData);
        object BuildPostsByDateChart(List<DateWithPlatforms> postData);
        object BuildInteractionChart(List<DateInteractionWithPlatforms> interactionData);
        object BuildWordCloudConfig(List<WorldCloudItemViewModel> words);
        object BuildCommentSentimentChart(List<SentimentWithPlatforms> sentiments);
        object BuildPostCommentBarChart(List<DailyStatViewModel> dailyStats);

        object BuildCommentSentimentSparklineConfig(List<SentimentWithPlatforms> sentiments);
        string GenerateTrendingHashtagHtml(IEnumerable<dynamic> hashtags);

       string GenerateTrendingSitesHtml(IEnumerable<dynamic> sites);
        string GenerateTrendingLinksHtml(IEnumerable<dynamic> links);

        


    }
}
