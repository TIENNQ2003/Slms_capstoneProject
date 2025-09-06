using Confluent.Kafka;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SLMS.Crawler.ViewModel.Kafka;
using SLMS.Crawler.Helper.Kafka;
using SLMS.Crawler.Service.Interface.Kafka;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SLMS.Crawler.Service.Implementation.Kafka.Producer
{
    public class KafkaProducerService : IEventBusProducerService
    {
        private readonly ProducerConfig _config;
        private readonly ILogger<KafkaProducerService> _logger;
        private readonly PartitionAwareProducer _partitionAwareProducer;

        public KafkaProducerService(IOptions<KafkaSettingsViewModel> kafkaOptions, ILogger<KafkaProducerService> logger)
        {
            _config = new ProducerConfig { BootstrapServers = kafkaOptions.Value.BootstrapServers };
            _logger = logger;
            _partitionAwareProducer = new PartitionAwareProducer(kafkaOptions);
        }

        public async Task PublishRoundRobinAsync(string topic, string message)
        {
            using var adminClient = new AdminClientBuilder(_config).Build();
            var metadata = adminClient.GetMetadata(topic, TimeSpan.FromSeconds(10));
            int partitionCount = metadata.Topics.FirstOrDefault(t => t.Topic == topic)?.Partitions.Count ?? 1;

            await _partitionAwareProducer.ProduceRoundRobinAsync(topic, message, partitionCount);

            _logger.LogInformation($"[RoundRobin] Message sent to topic '{topic}'");
        }

        public async Task PublishAsync(string topic, string message)
        {
            using var producer = new ProducerBuilder<Null, string>(_config).Build();
            var result = await producer.ProduceAsync(topic, new Message<Null, string> { Value = message });
            _logger.LogInformation($"[Default] Sent to topic '{topic}', offset: {result.Offset}");
        }
        public async Task PublishRadomAsync(string topic, string message)
        {
            using var producer = new ProducerBuilder<string, string>(_config).Build();

            // Tạo key ngẫu nhiên để Kafka phân phối đều (hash key → partition)
            var randomKey = Guid.NewGuid().ToString();

            var kafkaMessage = new Message<string, string>
            {
                Key = randomKey,
                Value = message
            };

            var result = await producer.ProduceAsync(topic, kafkaMessage);
            _logger.LogInformation($"[RandomKey] Sent to topic '{topic}', partition: {result.Partition}, offset: {result.Offset}");
        }
    }
}
