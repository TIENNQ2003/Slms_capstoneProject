using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.AI.Command.Kafka
{
    public class CrawlSearchAllRequestCommand
    {
        public Guid TopicId { get; set; }
        public DateTime PublishDateAfter { get; set; }
    }
}
