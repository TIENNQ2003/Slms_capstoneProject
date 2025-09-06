using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.ViewModel.Email {
    public class NegativeSentimentAlertViewModel {
        public Guid TopicId { get; set; }
        public string? TopicName { get; set; }
        public Guid UserId { get; set; }
        public int NegativePostCount { get; set; }
        public DateTime? LastCrawlDate { get; set; }
    }
}
