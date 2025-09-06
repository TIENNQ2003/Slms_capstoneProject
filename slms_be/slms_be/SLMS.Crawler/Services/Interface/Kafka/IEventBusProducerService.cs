using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Crawler.Service.Interface.Kafka
{
    public interface IEventBusProducerService
    {
        Task PublishAsync(string topic, string message);
        Task PublishRadomAsync(string topic, string message);
        Task PublishRoundRobinAsync(string topic, string message);
    }
}
