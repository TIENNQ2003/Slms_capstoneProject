using Confluent.Kafka.Admin;
using Confluent.Kafka;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SLMS.Crawler.ViewModel.Kafka;

namespace SLMS.Crawler.Helper.Kafka
{
    public class KafkaTopicHelper
    {
        private readonly KafkaSettingsViewModel _kafka;

        public KafkaTopicHelper(IOptions<KafkaSettingsViewModel> kafkaOptions)
        {
            _kafka = kafkaOptions.Value;
        }

        public async Task EnsureTopicExistsAsync(string topicName, int numPartitions = 3, short replicationFactor = 1)
        {
            var config = new AdminClientConfig
            {
                BootstrapServers = _kafka.BootstrapServers
            };

            using var adminClient = new AdminClientBuilder(config).Build();

            var metadata = adminClient.GetMetadata(TimeSpan.FromSeconds(10));
            if (metadata.Topics.Any(t => t.Topic == topicName))
            {
                // Topic đã tồn tại
                return;
            }

            var topicSpec = new TopicSpecification
            {
                Name = topicName,
                NumPartitions = numPartitions,
                ReplicationFactor = replicationFactor
            };

            try
            {
                await adminClient.CreateTopicsAsync(new List<TopicSpecification> { topicSpec });
            }
            catch (CreateTopicsException e)
            {
                if (e.Results[0].Error.Code != ErrorCode.TopicAlreadyExists)
                    throw; // chỉ throw nếu là lỗi khác
            }
        }
    }
}
