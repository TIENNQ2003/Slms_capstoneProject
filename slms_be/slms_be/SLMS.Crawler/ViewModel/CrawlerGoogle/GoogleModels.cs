using Newtonsoft.Json;
using System.Collections.Generic;
using System;

namespace SLMS.Crawl.ViewModel.CrawlerGoogle
{
    public class SerpApiNewsResult
    {
        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("link")]
        public string Link { get; set; }

        [JsonProperty("source")]
        public string Source { get; set; }

        [JsonProperty("snippet")]
        public string Snippet { get; set; }

        [JsonProperty("date")]
        public string Date { get; set; }
    }

    public class SerpApiNewsResponse
    {
        [JsonProperty("news_results")]
        public List<SerpApiNewsResult> NewsResults { get; set; }
    }

    public class NewsArticleOutputDto
    {
        public string Title { get; set; }
        public string Link { get; set; }
        public string Snippet { get; set; }
        public string FormattedDate { get; set; }
        public string PlainTextContent { get; set; }
    }

    public class ScrapedContent
    {
        public string Url { get; set; } = string.Empty;
        public string PlainText { get; set; } = string.Empty;
        public string ExtractedMainContent { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
        public string? Error { get; set; }
    }

    public class RapidApiArticleExtractorResponse
    {
        [JsonProperty("url")]
        public string Url { get; set; }
        [JsonProperty("title")]
        public string Title { get; set; }
        [JsonProperty("description")]
        public string Description { get; set; }
        [JsonProperty("links")]
        public List<string> Links { get; set; }
        [JsonProperty("image")]
        public string Image { get; set; }
        [JsonProperty("content")]
        public string Content { get; set; }
        [JsonProperty("author")]
        public string Author { get; set; }
        [JsonProperty("source")]
        public string Source { get; set; }
        [JsonProperty("published")]
        public string Published { get; set; }
        [JsonProperty("ttr")]
        public int Ttr { get; set; }
        [JsonProperty("md")]
        public string Md { get; set; }
    }
} 