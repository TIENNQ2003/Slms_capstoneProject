using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Helper.Statistic
{
    public class ExportReportHelper
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ExportReportHelper(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        protected async Task<string> GenerateBarChartImageAsync(string title, object chartData, string chartType)
        {
            var client = _httpClientFactory.CreateClient();

            // Cấu hình biểu đồ đẹp hơn với màu sắc và style Việt Nam
            var chartConfig = new
            {
                type = "bar",
                data = new
                {
                    labels = new[] { "01/07", "02/07", "03/07", "04/07", "05/07", "06/07", "07/07" },
                    datasets = new[]
                    {
                        new
                        {
                            label = title,
                            data = new[] { 10, 25, 15, 40, 30, 45, 35 },
                            borderColor = "#166fe5",
                            backgroundColor = "rgba(22, 111, 229, 0.1)",
                            borderWidth = 3,
                            fill = true,
                            tension = 0.4,
                            pointBackgroundColor = "#166fe5",
                            pointBorderColor = "#ffffff",
                            pointBorderWidth = 2,
                            pointRadius = 6,
                            pointHoverRadius = 8
                        }
                    }
                },
                options = new
                {
                    responsive = true,
                    plugins = new
                    {
                        title = new
                        {
                            display = true,
                            text = title,
                            font = new
                            {
                                size = 18,
                                weight = "bold"
                            },
                            color = "#2c3e50",
                            padding = 20
                        },
                        legend = new
                        {
                            display = true,
                            position = "top",
                            labels = new
                            {
                                font = new
                                {
                                    size = 12
                                },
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
                                font = new
                                {
                                    size = 14,
                                    weight = "bold"
                                },
                                color = "#2c3e50"
                            },
                            grid = new
                            {
                                color = "rgba(0,0,0,0.1)",
                                drawBorder = false
                            },
                            ticks = new
                            {
                                color = "#7f8c8d",
                                font = new
                                {
                                    size = 11
                                }
                            }
                        },
                        y = new
                        {
                            display = true,
                            title = new
                            {
                                display = true,
                                text = chartType == "sentiment" ? "Điểm cảm xúc" : "Số lượng tương tác",
                                font = new
                                {
                                    size = 14,
                                    weight = "bold"
                                },
                                color = "#2c3e50"
                            },
                            grid = new
                            {
                                color = "rgba(0,0,0,0.1)",
                                drawBorder = false
                            },
                            ticks = new
                            {
                                color = "#7f8c8d",
                                font = new
                                {
                                    size = 11
                                }
                            }
                        }
                    },
                    elements = new
                    {
                        point = new
                        {
                            hoverBorderWidth = 3
                        }
                    }
                }
            };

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

