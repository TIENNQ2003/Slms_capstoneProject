using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Command.Kafka
{
    public class CrawlRequestCommand
    {
        public Guid UserId { get; set; }
        public Guid TopicId { get; set; }
        public Guid? ObjectId { get; set; }
        public DateTime? PublishDateAfter { get; set; }
        public String? MaxCommentPerPost { get; set; }
        public String? MaxPostPerObject { get; set; }
        public String? MaxPostPerCrawlTopic { get; set; }
    }
}
