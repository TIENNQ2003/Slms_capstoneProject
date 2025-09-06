using Newtonsoft.Json;
using SLMS.Domain.Service.Interface.ExportToPdf.Chart;
using SLMS.Domain.ViewModel.Statistics;
using System.Text;

namespace SLMS.Domain.Service.Implementation.ExportToPdf.Chart
{
    public class ChartGenerationService : IChartGenerationService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IChartConfigurationBuilder _chartConfigBuilder;

        public ChartGenerationService(IHttpClientFactory httpClientFactory, IChartConfigurationBuilder chartConfigBuilder)
        {
            _httpClientFactory = httpClientFactory;
            _chartConfigBuilder = chartConfigBuilder;
        }

        public async Task<string> GeneratePostSentimentChartAsync(object sentimentData)
        {
            var chartConfig = _chartConfigBuilder.BuildSentimentChart(sentimentData);
            return await GenerateChartImageAsync(chartConfig, "bar");
        }

        public async Task<string> GeneratePostsByDateChartAsync(List<DateWithPlatforms> postData)
        {
            var chartConfig = _chartConfigBuilder.BuildPostsByDateChart(postData);
            return await GenerateChartImageAsync(chartConfig, "line");
        }

        public async Task<string> GenerateInteractionChartAsync(List<DateInteractionWithPlatforms> interactionData)
        {
            var chartConfig = _chartConfigBuilder.BuildInteractionChart(interactionData);
            return await GenerateChartImageAsync(chartConfig, "line");
        }

        public async Task<string> GenerateWordCloudAsync(List<WorldCloudItemViewModel> words)
        {
            var client = _httpClientFactory.CreateClient();
            var requestBody = _chartConfigBuilder.BuildWordCloudConfig(words);

            var json = JsonConvert.SerializeObject(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("https://quickchart.io/wordcloud", content);
            var imageBytes = await response.Content.ReadAsByteArrayAsync();

            return Convert.ToBase64String(imageBytes);
        }

        //public async Task<string> GenerateCommentSentimentChartAsync(List<SentimentWithPlatforms> sentiments)
        //{
        //    var chartConfig = _chartConfigBuilder.BuildCommentSentimentChart(sentiments);
        //    return await GenerateChartImageAsync(chartConfig, "line");
        //}

        public async Task<string> GenerateCommentSentimentSparklineAsync(List<SentimentWithPlatforms> sentiments)
        {
            var client = _httpClientFactory.CreateClient();

            try
            {
                // Build config cho sparkline
                var chartConfig = _chartConfigBuilder.BuildCommentSentimentSparklineConfig(sentiments);

                // Đảm bảo JSON có đúng cấu trúc với thuộc tính "chart"
                var requestBody = new
                {
                    chart = chartConfig
                };

                var json = JsonConvert.SerializeObject(requestBody);

                // Debug: Log JSON để kiểm tra
                Console.WriteLine($"QuickChart JSON: {json}");

                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await client.PostAsync("https://quickchart.io/chart", content);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new Exception($"QuickChart API error: {response.StatusCode} - {errorContent}");
                }

                var imageBytes = await response.Content.ReadAsByteArrayAsync();
                return Convert.ToBase64String(imageBytes);
            }
            catch (Exception ex)
            {
                // Log lỗi chi tiết
                Console.WriteLine($"Error generating chart: {ex.Message}");
                throw;
            }
        }
        public async Task<string> GeneratePostCommentBarChartAsync(List<DailyStatViewModel> dailyStats)
        {
            var chartConfig = _chartConfigBuilder.BuildPostCommentBarChart(dailyStats);
            return await GenerateChartImageAsync(chartConfig, "bar");
        }

        private async Task<string> GenerateChartImageAsync(object chartConfig, string chartType)
        {
            var client = _httpClientFactory.CreateClient();

            var requestBody = new
            {
                chart = chartConfig,
                width = 800,
                height = 500,
                backgroundColor = "#ffffff"
            };

            var json = JsonConvert.SerializeObject(requestBody);
            var response = await client.PostAsync("https://quickchart.io/chart",
                new StringContent(json, Encoding.UTF8, "application/json"));

            var imageBytes = await response.Content.ReadAsByteArrayAsync();
            return Convert.ToBase64String(imageBytes);
        }

    }
}
