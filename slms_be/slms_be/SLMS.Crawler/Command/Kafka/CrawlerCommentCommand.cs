using SLMS.Entity.EntityModel;

namespace SLMS.Crawler.Command.Kafka
{
    public class CrawlerCommentCommand
    {
        public List<Guid> PostIds { get; set; }
        public Platform Platform { get; set; }
        public Guid TopicId { get; set; }
        public String? MaxCommentPerPost { get; set; }
    }
}
