using Confluent.Kafka;
using Microsoft.Extensions.Options;
using SLMS.Crawler.ViewModel.Kafka;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Crawler.Helper.Kafka
{

    public class PartitionAwareProducer
    {
        private readonly ProducerConfig _config;
        private static int _roundRobinCounter = 0;

        public PartitionAwareProducer(IOptions<KafkaSettingsViewModel> kafkaOptions)
        {
            _config = new ProducerConfig
            {
                BootstrapServers = kafkaOptions.Value.BootstrapServers
            };
        }

        public async Task<bool> ProduceRoundRobinAsync(string topic, string message, int partitionCount)
        {
            // Dùng Interlocked để đảm bảo thread-safe khi tăng counter
            int counterValue = Interlocked.Increment(ref _roundRobinCounter);
            int partition = counterValue % partitionCount;

            using var producer = new ProducerBuilder<Null, string>(_config).Build();
            await producer.ProduceAsync(
                new TopicPartition(topic, new Partition(partition)),
                new Message<Null, string> { Value = message });

            return true;
        }
        public static void ResetCounter()
        {
            Interlocked.Exchange(ref _roundRobinCounter, 0);
        }
    }
} 
