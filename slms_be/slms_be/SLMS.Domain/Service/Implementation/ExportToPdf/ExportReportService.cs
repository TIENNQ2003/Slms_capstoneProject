using Newtonsoft.Json;
using SLMS.Domain.Command.ExportPdf;
using SLMS.Domain.Command.Statistics;
using SLMS.Domain.Service.Implementation.Statistic;
using SLMS.Domain.Service.Interface.ExportToPdf;
using SLMS.Domain.Service.Interface.ExportToPdf.Chart;
using SLMS.Domain.Service.Interface.Statistics;
using SLMS.Domain.ViewModel.Statistics;
using System;
using System.Collections.Generic;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Service.Implementation.ExportToPdf
{
    public class ExportReportService : IExportReportService
    {
        private readonly IStatisticsService _statisticsService;
        private readonly IChartGenerationService _chartGenerationService;
        private readonly IPdfGenerationService _pdfGenerationService;

        public ExportReportService(
            IStatisticsService statisticsService,
            IChartGenerationService chartGenerationService,
            IPdfGenerationService pdfGenerationService)
        {
            _statisticsService = statisticsService;
            _chartGenerationService = chartGenerationService;
            _pdfGenerationService = pdfGenerationService;
        }

        public async Task<byte[]> GeneratePdfReportAsync(ExportReportQuery request)
        {
            var charts = new List<ChartData>();

            // Sử dụng strategy pattern hoặc factory pattern để tạo charts
            var chartStrategies = new Dictionary<string, Func<Task<ChartData>>>
            {
                ["PostSentiment"] = async () => await CreatePostSentimentChart(request),
                ["PostByDate"] = async () => await CreatePostByDateChart(request),
                ["PostInteraction"] = async () => await CreatePostInteractionChart(request),
                ["WordCloud"] = async () => await CreateWordCloudChart(request),
                ["CommentSentiment"] = async () => await CreateCommentSentimentChart(request),
                ["TotalPostComment"] = async () => await CreateTotalPostCommentChart(request),
                ["PopularHasTag"] = async () => await CreateTrendingHashtagHtmlChart(request),
                ["MostActiveUrl"] = async () => await CreateTrendingLinksHtmlChart(request),
                ["MostActiveWebUrl"] = async () => await CreateTrendingSitesHtmlChart(request),
                ["TopPostMentions"] = async () => await TopPostByReaction(request)
            };

            foreach (var enabledChart in request.EnabledCharts ?? new List<string>())
            {
                if (chartStrategies.TryGetValue(enabledChart, out var strategy))
                {
                    var chart = await strategy();
                    if (chart != null)
                    {
                        charts.Add(chart);
                    }
                }
            }

            return _pdfGenerationService.GeneratePdfReport(request.FromDate, request.ToDate, charts);
        }

        private async Task<ChartData> CreatePostSentimentChart(ExportReportQuery request)
        {
            var sentimentData = await _statisticsService.GetPostSentimentByDate(new GetPostSentimentByDateQuery
            {
                TopicId = request.TopicId,
                FromDate = request.FromDate,
                ToDate = request.ToDate
            });

            var chartImage = await _chartGenerationService.GeneratePostSentimentChartAsync(sentimentData);

            return new ChartData
            {
                Title = "Diễn biến cảm xúc bài viết",
                Image = chartImage,
                Description = "Thống kê cảm xúc của các bài viết theo thời gian",
                ChartType = "sentiment"
            };
        }

        private async Task<ChartData> CreatePostByDateChart(ExportReportQuery request)
        {
            var postByDate = await _statisticsService.GetPostsByDate(new GetPostsByDateQuery
            {
                TopicId = request.TopicId,
                FromDate = request.FromDate,
                ToDate = request.ToDate
            });

            var postByDateData = postByDate.Data as List<DateWithPlatforms>;
            if (postByDateData?.Any() != true)
                return ReturnEmptyChart("Biểu đồ bài viết");

            var chartImage = await _chartGenerationService.GeneratePostsByDateChartAsync(postByDateData);

            return new ChartData
            {
                Title = "Biểu đồ bài viết",
                Image = chartImage,
                Description = "Thống kê số bài viết được đăng theo thời gian",
                ChartType = "post"
            };
        }

        private async Task<ChartData> CreatePostInteractionChart(ExportReportQuery request)
        {
            var interactionData = await _statisticsService.GetPostInteractionsByDate(new GetPostInteractionsByDateQuery
            {
                TopicId = request.TopicId,
                FromDate = request.FromDate,
                ToDate = request.ToDate
            });

            var interactionList = interactionData?.Data as List<DateInteractionWithPlatforms>;
            if (interactionList?.Any() != true) return ReturnEmptyChart("Biểu đồ tương tác theo ngày");

            var chartImage = await _chartGenerationService.GenerateInteractionChartAsync(interactionList);

            return new ChartData
            {
                Title = "Biểu đồ tương tác theo ngày",
                Image = chartImage,
                Description = "Thống kê số lượng tương tác với các bài viết theo thời gian",
                ChartType = "interaction"
            };
        }

        private async Task<ChartData> CreateWordCloudChart(ExportReportQuery request)
        {
            var wordCloud = await _statisticsService.GetWorldCloudByTopic(new GetWorldCloudTopicQuery
            {
                TopicId = request.TopicId,
                FromDate = request.FromDate,
                ToDate = request.ToDate
            });

            if (!(wordCloud?.Data is List<WorldCloudItemViewModel> cloudData) || !cloudData.Any())
                return ReturnEmptyChart("Bối cảnh thảo luận");

            cloudData = cloudData.Where(x => !string.IsNullOrWhiteSpace(x.text)).ToList();
            if (!cloudData.Any()) return ReturnEmptyChart("Bối cảnh thảo luận");

            cloudData = cloudData
                .Where(x => !string.IsNullOrWhiteSpace(x.text))
                .ToList();

            if (!cloudData.Any())
                return null;

           

            var wordCloudImageBase64 = await _chartGenerationService.GenerateWordCloudAsync(cloudData);

            return new ChartData
            {
                ChartType = "image",
                Image = wordCloudImageBase64,
                Description = "Bối cảnh thảo luận"
            };
        }

        //private async Task<ChartData> CreateCommentSentimentChart(ExportReportQuery request)
        //{
        //    var commentSentiment = await _statisticsService.GetCommentSentiment(new GetCommentSentimentQuery
        //    {
        //        TopicId = request.TopicId,
        //        FromDate = request.FromDate,
        //        ToDate = request.ToDate
        //    });

        //    if (!(commentSentiment?.Data is List<SentimentWithPlatforms> data) || !data.Any())
        //        return ReturnEmptyChart("Biểu đồ cảm xúc bài viết");

        //    var image = await _chartGenerationService.GenerateCommentSentimentChartAsync(data);

        //    return new ChartData
        //    {
        //        ChartType = "image",
        //        Image = image,
        //        Description = "Biểu đồ cảm xúc bài viết"
        //    };
        //}

        private async Task<ChartData> CreateCommentSentimentChart(ExportReportQuery request)
        {
            var commentSentiment = await _statisticsService.GetCommentSentiment(new GetCommentSentimentQuery
            {
                TopicId = request.TopicId,
                FromDate = request.FromDate,
                ToDate = request.ToDate
            });

            if (!(commentSentiment?.Data is List<SentimentWithPlatforms> data) || !data.Any())
                return ReturnEmptyChart("Biểu đồ cảm xúc bình luận");

            // Lọc dữ liệu hợp lệ (nếu có cần thiết)
            data = data.Where(x => x.TotalComments > 0).ToList();
            if (!data.Any())
                return ReturnEmptyChart("Biểu đồ cảm xúc bình luận");

            // Gọi service tạo sparkline
            var image = await _chartGenerationService.GenerateCommentSentimentSparklineAsync(data);

            return new ChartData
            {
                ChartType = "image",
                Image = image,
                Description = "Biểu đồ cảm xúc bình luận"
            };
        }


        private async Task<ChartData> TopPostByReaction(ExportReportQuery request)
        {
            var topPosts = await _statisticsService.GetTopPostsByReaction(new GetTopPostsByReactionQuery
            {
                TopicId = request.TopicId,
                FromDate = request.FromDate,
                ToDate = request.ToDate,
                Number = 8,
            });

            var data = JsonConvert.DeserializeObject<List<TopPostByReaction>>(
                JsonConvert.SerializeObject(topPosts.Data)
            );

            if (data == null || !data.Any())
            {
                return new ChartData
                {
                    ChartType = "html",
                    HtmlContent = ReturnHtmlEmptyData(),
                    Description = "📌 Top bài viết theo tương tác"
                };
            }

            var html = $@"
    <meta charset='UTF-8'>
    <div style='font-family: Arial, sans-serif; background: #f8fafc; padding: 20px; min-height: 100vh;'>
        
        <!-- Header -->
        <div style='text-align: center; margin-bottom: 25px; padding: 20px; background: #166fe5; color: white; border-radius: 8px;'>
            <h2 style='margin: 0; font-size: 22px; font-weight: bold;'>🔥 TOP BÀI VIẾT THEO TƯƠNG TÁC</h2>
            <p style='margin: 8px 0 0 0; font-size: 14px; opacity: 0.9;'>
                Từ {request.FromDate:dd/MM/yyyy} đến {request.ToDate:dd/MM/yyyy}
            </p>
        </div>
        
        <!-- Posts List -->
        <div style='max-width: 800px; margin: 0 auto;'>";

            int index = 1;
            foreach (var post in data)
            {
                html += $@"
            <a href='{post.OriginUrl}' target='_blank' style='text-decoration: none; color: inherit; display: block; margin-bottom: 15px;'>
                <div style='background: white; border: 2px solid #e2e8f0; border-radius: 8px; padding: 18px; transition: all 0.2s ease;'
                     onmouseover='this.style.borderColor=""#166fe5""; this.style.transform=""translateY(-2px)""; this.style.boxShadow=""0 4px 12px rgba(22, 111, 229, 0.15)"";'
                     onmouseout='this.style.borderColor=""#e2e8f0""; this.style.transform=""translateY(0)""; this.style.boxShadow=""none"";'>
                    
                    <div style='display: flex; align-items: center; gap: 12px; margin-bottom: 8px;'>
                        <span style='background: #166fe5; color: white; width: 24px; height: 24px; border-radius: 50%; display: flex; align-items: center; justify-content: center; font-size: 12px; font-weight: bold;'>
                            {index}
                        </span>
                        <span style='font-size: 16px; font-weight: 600; color: #1e293b; flex: 1;'>
                            {System.Net.WebUtility.HtmlEncode(post.Title ?? "(Không có tiêu đề)")}
                        </span>
                        <span style='font-size: 12px; color: #64748b; background: #f1f5f9; padding: 4px 8px; border-radius: 4px;'>
                            {post.PublishDate:dd/MM/yyyy}
                        </span>
                    </div>
                    
                  
                </div>
            </a>";
                index++;
            }

            html += @"
        </div>
    </div>";

            return new ChartData
            {
                ChartType = "html",
                HtmlContent = html,
                Description = "📌 Top bài viết theo tương tác"
            };
        }
        private async Task<ChartData> CreateTotalPostCommentChart(ExportReportQuery request)
        {
            var totals = await _statisticsService.GetTotalPostsAndCommentsByUser(new GetTotalPostsAndCommentsByUserQuery
            {
                FromDate = request.FromDate,
                ToDate = request.ToDate,
                TopicId = request.TopicId,
            });

    

            var data = JsonConvert.DeserializeObject<TotalPostsAndCommentsViewModel>(
                        JsonConvert.SerializeObject(totals.Data)
 );

            if (data == null)
            {
                return new ChartData
                {
                    ChartType = "html",
                    HtmlContent = ReturnHtmlEmptyData(),
                    Description = "Tóm tắt thống kê"
                };
            }

            var summaryHtml = GenerateSummaryHtml(data, request.FromDate, request.ToDate);

            return new ChartData
            {
                ChartType = "html",
                HtmlContent = summaryHtml,
                Description = "Tóm tắt thống kê tổng quan"
            };
        }

        private async Task<ChartData> CreateTrendingHashtagHtmlChart(ExportReportQuery request)
        {
            var trending = await _statisticsService.GetTrendingOverview(new GetTrendingOverviewQuery
            {
                TopicId = request.TopicId,
                FromDate = request.FromDate,
                ToDate = request.ToDate
            });

            if (trending?.Data == null)
            {
                return new ChartData
                {
                    ChartType = "html",
                    HtmlContent = ReturnHtmlEmptyData(),
                    Description = "Hashtag thịnh hành"
                };
            }

            var json = JsonConvert.SerializeObject(trending.Data);
            var trendingData = JsonConvert.DeserializeObject<TrendingOverviewData>(json);

            if (trendingData?.Hashtags == null || !trendingData.Hashtags.Any())
            {
                return new ChartData
                {
                    ChartType = "html",
                    HtmlContent = ReturnHtmlEmptyData(),
                    Description = "Hashtag thịnh hành"
                };
            }

            var html = GenerateTrendingHtmlTable(
                "Top Hashtags",
                new[] { "STT", "Hashtag", "Số lượng" },
                trendingData.Hashtags.Select((x, i) => new[]
                {
            $"{i + 1}",
            x.Hashtag ?? "N/A",  // Sử dụng x.Hashtag thay vì x.Value
            x.Count.ToString()
                })
            );

            return new ChartData
            {
                ChartType = "html",
                HtmlContent = html,
                Description = "Hashtag thịnh hành"
            };
        }

        private async Task<ChartData> CreateTrendingLinksHtmlChart(ExportReportQuery request)
        {
            var trending = await _statisticsService.GetTrendingOverview(new GetTrendingOverviewQuery
            {
                TopicId = request.TopicId,
                FromDate = request.FromDate,
                ToDate = request.ToDate
            });

            //if (trending?.Data == null)
            //{
            //    return new ChartData
            //    {
            //        ChartType = "html",
            //        HtmlContent = "<p>Không có dữ liệu đường dẫn nổi bật.</p>",
            //        Description = "Đường dẫn nổi bật"
            //    };
            //}

            var json = JsonConvert.SerializeObject(trending.Data);
            var trendingData = JsonConvert.DeserializeObject<TrendingOverviewData>(json);

            if (trendingData?.Links == null || !trendingData.Links.Any())
            {
                return new ChartData
                {
                    ChartType = "html",
                    HtmlContent = ReturnHtmlEmptyData(),
                    Description = "Đường dẫn nổi bật"
                };
            }

            var html = GenerateTrendingHtmlTable(
                "Đường dẫn nổi bật",
                new[] { "STT", "URL", "Số lượng" },
                trendingData.Links.Select((x, i) => new[]
                {
            $"{i + 1}",
            $"<a href='{x.Url ?? "#"}'>{x.Url ?? "N/A"}</a>",  // Sử dụng x.Url thay vì x.Value
            x.Count.ToString()
                })
            );

            return new ChartData
            {
                ChartType = "html",
                HtmlContent = html,
                Description = "Đường dẫn nổi bật"
            };
        }

        private async Task<ChartData> CreateTrendingSitesHtmlChart(ExportReportQuery request)
        {
            var trending = await _statisticsService.GetTrendingOverview(new GetTrendingOverviewQuery
            {
                TopicId = request.TopicId,
                FromDate = request.FromDate,
                ToDate = request.ToDate
            });

            if (trending?.Data == null)
            {
                return new ChartData
                {
                    ChartType = "html",
                    HtmlContent = ReturnHtmlEmptyData(),
                    Description = "Hashtag thịnh hành"
                };
            }

       

            var json = JsonConvert.SerializeObject(trending.Data);
            var trendingData = JsonConvert.DeserializeObject<TrendingOverviewData>(json);

            if (trendingData?.Sites == null || !trendingData.Sites.Any())
            {
                return new ChartData
                {
                    ChartType = "html",
                    HtmlContent = ReturnHtmlEmptyData(),
                    Description = "Website nổi bật"
                };
            }

            var html = GenerateTrendingHtmlTable(
                "Website nổi bật",
                new[] { "STT", "Tên miền", "Số lượng" },
                trendingData.Sites.Select((x, i) => new[]
                {
            $"{i + 1}",
            x.Host ?? "N/A",  // Sử dụng x.Host thay vì x.Value
            x.Count.ToString()
                })
            );

            return new ChartData
            {
                ChartType = "html",
                HtmlContent = html,
                Description = "Website nổi bật"
            };
        }

        private ChartData ReturnEmptyChart(string description)
        {
            return new ChartData
            {
                ChartType = "html",
                HtmlContent = ReturnHtmlEmptyData(),
                Description = description
            };
        }

        public string ReturnHtmlEmptyData()
        {
            return @"
             <meta charset='UTF-8'>
                <div style='font-family: ""Segoe UI"", ""Roboto"", ""Arial"", ""Helvetica"", sans-serif; 
                           font-size: 14px; 
                           color: #166fe5; 
                           text-align: center; 
                           padding: 20px;
                           background: linear-gradient(135deg, #f0f8ff, #e6f3ff);
                           border: 2px solid #166fe5;
                           border-radius: 12px;
                           box-shadow: 0 4px 12px rgba(22, 111, 229, 0.15);'>
                    <i class='fas fa-hashtag' style='color: #166fe5; font-size: 28px; margin-bottom: 15px; opacity: 0.8;'></i>
                    <p style='margin: 10px 0; font-weight: 600; color: #166fe5; font-size: 16px;'>Không có dữ liệu</p>
                    
                   
                </div>";
        }

        public string GenerateTrendingHtmlTable(string title, string[] headers, IEnumerable<string[]> rows)
        {
            var headerRow = string.Join("", headers.Select(h => $"<th style='padding: 8px; border-bottom: 1px solid #ccc'>{h}</th>"));
            var bodyRows = string.Join("", rows.Select(row =>
                $"<tr>{string.Join("", row.Select(cell => $"<td style='padding: 6px 8px; border-bottom: 1px solid #eee'>{cell}</td>"))}</tr>"
            ));

            return $@"
                       <meta charset='UTF-8'>
                        <div style='margin-bottom: 24px; font-family: Arial'>
                            <h3 style='color: #166fe5'>{title}</h3>
                            <table style='width: 100%; border-collapse: collapse; font-size: 13px'>
                                <thead><tr>{headerRow}</tr></thead>
                                <tbody>{bodyRows}</tbody>
                            </table>
                        </div>";
        }

        private string GenerateSummaryHtml(TotalPostsAndCommentsViewModel data, DateTime fromDate, DateTime toDate)
        {
            // Tính toán các chỉ số phụ
            var totalMentions = data.PositiveMentions + data.NegativeMentions;
            var positiveRate = totalMentions > 0 ? (data.PositiveMentions * 100.0 / totalMentions) : 0;
            var negativeRate = totalMentions > 0 ? (data.NegativeMentions * 100.0 / totalMentions) : 0;
            var avgReachPerPost = data.TotalPosts > 0 ? (data.TotalReach / data.TotalPosts) : 0;
            var avgCommentsPerPost = data.TotalPosts > 0 ? (data.TotalComments / data.TotalPosts) : 0;
            var avgReactionsPerPost = data.TotalPosts > 0 ? (data.TotalReactions / data.TotalPosts) : 0;

            // Lấy thống kê từ DailyStats (chỉ những ngày có dữ liệu)
            var activeDays = data.DailyStats?.Where(d => d.TotalPosts > 0 || d.TotalComments > 0).ToList() ?? new List<DailyStatViewModel>();
            var peakDay = activeDays.OrderByDescending(d => d.TotalPosts + d.TotalComments).FirstOrDefault();

            return $@"
                    <meta charset='UTF-8'>
                    <div style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>
                        <!-- Header -->
                        <div style='text-align: center; margin-bottom: 30px; padding: 20px; background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); color: white; border-radius: 10px;'>
                            <h2 style='margin: 0; font-size: 24px; font-weight: bold;'>📊 TÓM TẮT THỐNG KÊ TỔNG QUAN</h2>
                            <p style='margin: 10px 0 0 0; font-size: 14px; opacity: 0.9;'>
                                Từ {fromDate:dd/MM/yyyy} đến {toDate:dd/MM/yyyy}
                            </p>
                        </div>

                        <!-- Main Stats Grid -->
                        <div style='display: grid; grid-template-columns: repeat(auto-fit, minmax(200px, 1fr)); gap: 15px; margin-bottom: 25px;'>
                            <div style='background: #f8fafc; border-left: 4px solid #3b82f6; padding: 15px; border-radius: 5px;'>
                                <div style='font-size: 24px; font-weight: bold; color: #3b82f6;'>{data.TotalPosts:N0}</div>
                                <div style='font-size: 12px; color: #64748b; margin-top: 5px;'>Tổng bài viết</div>
                            </div>
                            <div style='background: #f8fafc; border-left: 4px solid #10b981; padding: 15px; border-radius: 5px;'>
                                <div style='font-size: 24px; font-weight: bold; color: #10b981;'>{data.TotalComments:N0}</div>
                                <div style='font-size: 12px; color: #64748b; margin-top: 5px;'>Tổng bình luận</div>
                            </div>
                            <div style='background: #f8fafc; border-left: 4px solid #f59e0b; padding: 15px; border-radius: 5px;'>
                                <div style='font-size: 24px; font-weight: bold; color: #f59e0b;'>{data.TotalReach:N0}</div>
                                <div style='font-size: 12px; color: #64748b; margin-top: 5px;'>Tổng lượt tiếp cận</div>
                            </div>
                            <div style='background: #f8fafc; border-left: 4px solid #ef4444; padding: 15px; border-radius: 5px;'>
                                <div style='font-size: 24px; font-weight: bold; color: #ef4444;'>{data.TotalReactions:N0}</div>
                                <div style='font-size: 12px; color: #64748b; margin-top: 5px;'>Tổng tương tác</div>
                            </div>
                        </div>

                        <!-- Engagement & Sentiment -->
                        <div style='display: grid; grid-template-columns: 1fr 1fr; gap: 20px; margin-bottom: 25px;'>
                            <div style='background: white; border: 1px solid #e2e8f0; border-radius: 8px; padding: 20px;'>
                                <h3 style='margin: 0 0 15px 0; color: #1e293b; font-size: 16px;'>💬 Mức độ tương tác</h3>
                                <div style='margin-bottom: 10px;'>
                                    <span style='color: #64748b; font-size: 13px;'>Trung bình tiếp cận/bài:</span>
                                    <span style='float: right; font-weight: bold; color: #1e293b;'>{avgReachPerPost:N0}</span>
                                </div>
                                <div style='margin-bottom: 10px;'>
                                    <span style='color: #64748b; font-size: 13px;'>Trung bình bình luận/bài:</span>
                                    <span style='float: right; font-weight: bold; color: #1e293b;'>{avgCommentsPerPost:F1}</span>
                                </div>
                                <div>
                                    <span style='color: #64748b; font-size: 13px;'>Trung bình tương tác/bài:</span>
                                    <span style='float: right; font-weight: bold; color: #1e293b;'>{avgReactionsPerPost:N0}</span>
                                </div>
                            </div>

                            <div style='background: white; border: 1px solid #e2e8f0; border-radius: 8px; padding: 20px;'>
                                <h3 style='margin: 0 0 15px 0; color: #1e293b; font-size: 16px;'>😊 Phân tích cảm xúc</h3>
                                <div style='margin-bottom: 10px;'>
                                    <span style='color: #64748b; font-size: 13px;'>Tích cực:</span>
                                    <span style='float: right; font-weight: bold; color: #10b981;'>{data.PositiveMentions} ({positiveRate:F1}%)</span>
                                </div>
                                <div style='margin-bottom: 10px;'>
                                    <span style='color: #64748b; font-size: 13px;'>Tiêu cực:</span>
                                    <span style='float: right; font-weight: bold; color: #ef4444;'>{data.NegativeMentions} ({negativeRate:F1}%)</span>
                                </div>
                                <div>
                                    <span style='color: #64748b; font-size: 13px;'>Tổng đánh giá:</span>
                                    <span style='float: right; font-weight: bold; color: #1e293b;'>{totalMentions}</span>
                                </div>
                            </div>
                        </div>

                        <!-- Platform & Content -->
                        <div style='display: grid; grid-template-columns: 1fr 1fr; gap: 20px; margin-bottom: 25px;'>
                            <div style='background: white; border: 1px solid #e2e8f0; border-radius: 8px; padding: 20px;'>
                                <h3 style='margin: 0 0 15px 0; color: #1e293b; font-size: 16px;'>🌐 Phân bố nền tảng</h3>
                                <div style='margin-bottom: 10px;'>
                                    <span style='color: #64748b; font-size: 13px;'>Mạng xã hội:</span>
                                    <span style='float: right; font-weight: bold; color: #3b82f6;'>{data.SocialMentions}</span>
                                </div>
                                <div style='margin-bottom: 10px;'>
                                    <span style='color: #64748b; font-size: 13px;'>Khác:</span>
                                    <span style='float: right; font-weight: bold; color: #64748b;'>{data.NonSocialMentions}</span>
                                </div>
                                <div>
                                    <span style='color: #64748b; font-size: 13px;'>Tiếp cận MXH:</span>
                                    <span style='float: right; font-weight: bold; color: #3b82f6;'>{data.SocialReach:N0}</span>
                                </div>
                            </div>

                            <div style='background: white; border: 1px solid #e2e8f0; border-radius: 8px; padding: 20px;'>
                                <h3 style='margin: 0 0 15px 0; color: #1e293b; font-size: 16px;'>📈 Giá trị truyền thông</h3>
                                <div style='margin-bottom: 10px;'>
                                    <span style='color: #64748b; font-size: 13px;'>Nội dung người dùng:</span>
                                    <span style='float: right; font-weight: bold; color: #8b5cf6;'>{data.UserGeneratedContent}</span>
                                </div>
                                <div style='margin-bottom: 10px;'>
                                    <span style='color: #64748b; font-size: 13px;'>AVE (ước tính):</span>
                                    <span style='float: right; font-weight: bold; color: #059669;'>{data.AVE:N0} VNĐ</span>
                                </div>
                                <div>
                                    <span style='color: #64748b; font-size: 13px;'>Ngày hoạt động:</span>
                                    <span style='float: right; font-weight: bold; color: #1e293b;'>{activeDays.Count} ngày</span>
                                </div>
                            </div>
                        </div>

                        {(peakDay != null ? $@"
                        <!-- Peak Performance -->
                        <div style='background: linear-gradient(135deg, #fef3c7 0%, #fcd34d 100%); border-radius: 8px; padding: 20px; margin-bottom: 20px;'>
                            <h3 style='margin: 0 0 10px 0; color: #92400e; font-size: 16px;'>🏆 Ngày hoạt động cao nhất</h3>
                            <div style='color: #92400e;'>
                                <strong>{DateTime.Parse(peakDay.Date):dd/MM/yyyy}</strong> - 
                                {peakDay.TotalPosts} bài viết, {peakDay.TotalComments} bình luận, 
                                {peakDay.TotalReach:N0} lượt tiếp cận
                            </div>
                        </div>" : "")}

                        <!-- Footer Notes -->
                        <div style='background: #f1f5f9; border-radius: 6px; padding: 15px; font-size: 12px; color: #64748b; text-align: center;'>
                            <p style='margin: 0;'>📝 <strong>Ghi chú:</strong> Dữ liệu được tổng hợp từ tất cả các nền tảng trong khoảng thời gian được chọn.</p>
                            <p style='margin: 5px 0 0 0;'>AVE (Advertising Value Equivalent) được tính bằng 7% tổng lượt tiếp cận.</p>
                        </div>
                    </div>";
        }
    }
}
