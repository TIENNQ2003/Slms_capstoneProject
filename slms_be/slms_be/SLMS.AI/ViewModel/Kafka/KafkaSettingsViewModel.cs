using Confluent.Kafka;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.AI.ViewModel.Kafka
{
    public class KafkaSettingsViewModel
    {
        public string BootstrapServers { get; set; } = default!;
        public string TopicCrawl { get; set; } = default!;
        public string TopicTriggerFacebook { get; set; } = default!;
        public string CommentCrawl { get; set; } = default!;
        public string SentimentPostTriggerTiktok { get; set; } = default!;
        public string SentimentCommentTriggerTiktok { get; set; } = default!;
        public string SentimentPostTriggerYoutube { get; set; } = default!;
        public string SentimentCommentTriggerYoutube { get; set; } = default!;
        public string SentimentPostTriggerFacebook { get; set; } = default!;
        public string SentimentCommentTriggerFacebook { get; set; } = default!;
        public string CrawlingNotification { get; set; } = default!;
        public string Notification { get; set; } = default!;
        public string GetMediaEffectSummary { get; set; } = default!;
        public string CheckApiKeyStatus { get; set; } = default!;
        public string UpdatePostTrigger { get; set; } = default!;
        public string CreatePostTrigger { get; set; } = default!;
        public string UpdateCommentTrigger { get; set; } = default!;
        public string CreateCommentTrigger { get; set; } = default!;
        public string ConsumerGroupId { get; set; } = default!;
        public string AutoOffsetReset { get; set; }
        public bool EnableAutoCommit { get; set; }
        public int MaxPollIntervalMs { get; set; }
        public int MaxPollRecords { get; set; }
        public string GoogleNewsCrawled { get; set; } = default!;
        public string GoogleNewsExtracted { get; set; } = default!;
    }
}
