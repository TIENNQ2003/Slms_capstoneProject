using SLMS.Domain.Service.Interface.ExportToPdf.Chart;
using SLMS.Domain.ViewModel.Statistics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Service.Implementation.ExportToPdf.Chart
{
    public class ChartConfigurationBuilder : IChartConfigurationBuilder
    {
        private readonly Dictionary<string, string> _platformColors = new()
    {
        { "Facebook", "#1877F2" },
        { "Tiktok", "#1c1c1c" },
        { "Youtube", "#FF0000" },
        { "Website", "#00B09B" }
    };

        public object BuildCommentSentimentSparklineConfig(List<SentimentWithPlatforms> sentiments)
        {
            if (sentiments == null || !sentiments.Any())
                return null;

            // Tính tổng cho từng loại sentiment
            var positiveTotal = sentiments
                .Where(s => s.CommentSentimentType == "Positive")
                .Sum(s => s.TotalComments);

            var negativeTotal = sentiments
                .Where(s => s.CommentSentimentType == "Negative")
                .Sum(s => s.TotalComments);

            var neutralTotal = sentiments
                .Where(s => s.CommentSentimentType == "Neutral")
                .Sum(s => s.TotalComments);

            return new
            {
                type = "bar",
                data = new
                {
                    labels = new[] { "Cảm xúc bình luận" }, // Label có ý nghĩa hơn
                    datasets = new[]
                    {
                new
                {
                    label = "Tích cực",
                    data = new[] { positiveTotal },
                    backgroundColor = "#4caf50",
                    borderColor = "#4caf50",
                    borderWidth = 1
                },
                new
                {
                    label = "Tiêu cực",
                    data = new[] { negativeTotal },
                    backgroundColor = "#f44336",
                    borderColor = "#f44336",
                    borderWidth = 1
                },
                new
                {
                    label = "Trung lập",
                    data = new[] { neutralTotal },
                    backgroundColor = "#9e9e9e",
                    borderColor = "#9e9e9e",
                    borderWidth = 1
                }
            }
                },
                options = new
                {
                    responsive = true,
                    plugins = new
                    {
                        legend = new
                        {
                            display = true, // Hiển thị legend để thấy labels
                            position = "top"
                        },
                        tooltip = new
                        {
                            enabled = true
                        }
                    },
                    scales = new
                    {
                        x = new
                        {
                            display = true, // Hiển thị trục X
                            ticks = new
                            {
                                font = new
                                {
                                    size = 12
                                }
                            },
                            grid = new
                            {
                                display = false // Có thể ẩn grid để gọn hơn
                            }
                        },
                        y = new
                        {
                            display = false,
                            beginAtZero = true
                        }
                    }
                }
            };
        }
        public object BuildSentimentChart(object sentimentData)
        {
            return new
            {
                type = "bar",
                data = new
                {
                    labels = new[] { "Tích cực", "Tiêu cực", "Trung lập" },
                    datasets = new[]
                    {
                new
                {
                    label = "Số lượng",
                    data = new[] { 45, 25, 30 }, // TODO: map từ sentimentData
                    backgroundColor = new[] { "#4caf50", "#f44336", "#9e9e9e" }
                }
            }   
                },
                options = BuildChartOptions("Biểu đồ cảm xúc bài viết", "Số lượng bài viết")
            };
        }

        public object BuildPostsByDateChart(List<DateWithPlatforms> postData)
        {
            var labels = postData
                .OrderBy(d => d.Date)
                .Select(d => d.Date.ToString("dd/MM"))
                .ToList();

            var platforms = new[] { "Facebook", "Tiktok", "Youtube", "Website" };

            var datasets = platforms.Select(platform => new
            {
                label = platform,
                data = postData.Select(d =>
                    d.Platforms.FirstOrDefault(p => p.Platform == platform)?.PostCount ?? 0
                ).ToList(),
                backgroundColor = _platformColors.GetValueOrDefault(platform, "#999999")
            }).ToList();

            return new
            {
                type = "bar",
                data = new { labels, datasets },
                options = BuildChartOptions("Biểu đồ bài viết theo ngày", "Số bài viết")
            };
        }

        public object BuildInteractionChart(List<DateInteractionWithPlatforms> interactionData)
        {
            var labels = interactionData.Select(x => x.Date.ToString("dd/MM")).ToList();

            var datasets = new List<object>
    {
        new
        {
            label = "Reactions",
            data = interactionData.Select(x => x.TotalReactions).ToList(),
            borderColor = "#166fe5",
            backgroundColor = "rgba(22, 111, 229, 0.2)",
            fill = true,
            tension = 0.4,
            pointRadius = 4,
            pointHoverRadius = 6,
            borderWidth = 3
        },
        new
        {
            label = "Comments",
            data = interactionData.Select(x => x.TotalComments).ToList(),
            borderColor = "#27ae60",
            backgroundColor = "rgba(39, 174, 96, 0.2)",
            fill = true,
            tension = 0.4,
            pointRadius = 4,
            pointHoverRadius = 6,
            borderWidth = 3
        },
        new
        {
            label = "Reshares",
            data = interactionData.Select(x => x.TotalReshares).ToList(),
            borderColor = "#f39c12",
            backgroundColor = "rgba(243, 156, 18, 0.2)",
            fill = true,
            tension = 0.4,
            pointRadius = 4,
            pointHoverRadius = 6,
            borderWidth = 3
        }
    };

            return new
            {
                type = "line",
                data = new { labels, datasets },
                options = BuildChartOptions("Biểu đồ tương tác bài viết", "Số lượng tương tác")
            };
        }



        public object BuildWordCloudConfig(List<WorldCloudItemViewModel> words)
        {
            // Tạo danh sách từ lặp lại theo tần suất
            var wordList = new List<string>();

            foreach (var w in words.Where(w => !string.IsNullOrWhiteSpace(w.text)))
            {
                var decoded = WebUtility.HtmlDecode(w.text.Trim());
                for (int i = 0; i < w.value; i++)
                {
                    wordList.Add(decoded);
                }
            }

            var textString = string.Join(" ", wordList);

            return new
            {
                text = textString,                // 🔹 bắt buộc
                format = "png",
                width = 800,
                height = 600,
                backgroundColor = "white",
                fontFamily = "DejaVu Sans",
                language = "vie",                  // hỗ trợ tiếng Việt
               
                    };
        }
        public object BuildCommentSentimentChart(List<SentimentWithPlatforms> sentiments)
        {
            var platforms = new[] { "Facebook", "Tiktok", "Youtube", "Website" };

            var datasets = sentiments.Select(s => new
            {
                label = s.CommentSentimentType,
                data = platforms.Select(p =>
                {
                    var platformData = s.Platforms.FirstOrDefault(x => x.Platform == p);
                    return platformData?.TotalComments ?? 0;
                }).ToList(),
                fill = false,
                tension = 0.1
            }).ToList();

            return new
            {
                type = "line",
                data = new { labels = platforms, datasets },
                options = BuildChartOptions("Biểu đồ cảm xúc bình luận theo nền tảng", "Số bình luận")
            };
        }

        public object BuildPostCommentBarChart(List<DailyStatViewModel> dailyStats)
        {
            var labels = dailyStats.Select(x => DateTime.Parse(x.Date).ToString("dd/MM")).ToList();

            var datasets = new List<object>
        {
            new
            {
                label = "Bài viết",
                data = dailyStats.Select(x => x.TotalPosts).ToList(),
                backgroundColor = "#3498db"
            },
            new
            {
                label = "Bình luận",
                data = dailyStats.Select(x => x.TotalComments).ToList(),
                backgroundColor = "#2ecc71"
            }
        };

            return new
            {
                type = "bar",
                data = new { labels, datasets },
                options = BuildChartOptions("Thống kê Bài viết và Bình luận theo ngày", "Số lượng")
            };
        }

        private object BuildChartOptions(string title, string yAxisTitle)
        {
            return new
            {
                responsive = true,
                plugins = new
                {
                    title = new
                    {
                        display = true,
                        text = title,
                        font = new { size = 18, weight = "bold" },
                        color = "#2c3e50",
                        padding = 20
                    },
                    legend = new
                    {
                        display = true,
                        position = "top",
                        labels = new
                        {
                            font = new { size = 12 },
                            color = "#2c3e50",
                            usePointStyle = true,
                            padding = 20
                        }
                    }
                },
                scales = new
                {
                    x = new
                    {
                        display = true,
                        title = new
                        {
                            display = true,
                            text = "Ngày",
                            font = new { size = 14, weight = "bold" },
                            color = "#2c3e50"
                        },
                        grid = new { color = "rgba(0,0,0,0.1)", drawBorder = false },
                        ticks = new { color = "#7f8c8d", font = new { size = 11 } }
                    },
                    y = new
                    {
                        display = true,
                        title = new
                        {
                            display = true,
                            text = yAxisTitle,
                            font = new { size = 14, weight = "bold" },
                            color = "#2c3e50"
                        },
                        grid = new { color = "rgba(0,0,0,0.1)", drawBorder = false },
                        ticks = new { color = "#7f8c8d", font = new { size = 11 } }
                    }
                }
            };
        }


        public string GenerateTrendingHashtagHtml(IEnumerable<dynamic> hashtags)
        {
            var rows = hashtags?.Select((h, i) =>
                $"<tr><td>{i + 1}</td><td>{h.hashtag}</td><td>{h.count}</td></tr>") ?? Enumerable.Empty<string>();

            return WrapHtmlTable("Top Hashtags", new[] { "STT", "Hashtag", "Số lượng" }, rows);
        }

        public string GenerateTrendingLinksHtml(IEnumerable<dynamic> links)
        {
            var rows = links?.Select((l, i) =>
                $"<tr><td>{i + 1}</td><td><a href='{l.url}'>{l.url}</a></td><td>{l.count}</td></tr>") ?? Enumerable.Empty<string>();

            return WrapHtmlTable("Đường dẫn nổi bật", new[] { "STT", "URL", "Số lượng" }, rows);
        }

        public string GenerateTrendingSitesHtml(IEnumerable<dynamic> sites)
        {
            var rows = sites?.Select((s, i) =>
                $"<tr><td>{i + 1}</td><td>{s.host}</td><td>{s.count}</td></tr>") ?? Enumerable.Empty<string>();

            return WrapHtmlTable("Website nổi bật", new[] { "STT", "Tên miền", "Số lượng" }, rows);
        }

        public string WrapHtmlTable(string title, string[] headers, IEnumerable<string> rows)
        {
            var headerHtml = string.Join("", headers.Select(h => $"<th style='padding: 6px; border-bottom: 1px solid #ddd'>{h}</th>"));
            var bodyHtml = string.Join("", rows);

            return $@"
        <div style='margin-bottom: 24px;'>
            <h3 style='color: #166fe5'>{title}</h3>
            <table style='width: 100%; border-collapse: collapse; font-size: 14px'>
                <thead><tr>{headerHtml}</tr></thead>
                <tbody>{bodyHtml}</tbody>
            </table>
        </div>";
        }

      

    }
}
