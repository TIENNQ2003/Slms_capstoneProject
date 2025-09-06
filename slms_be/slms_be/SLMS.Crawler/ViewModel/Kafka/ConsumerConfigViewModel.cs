using Confluent.Kafka;

namespace SLMS.AI.ViewModel.Kafka
{
    public class ConsumerConfigViewModel
    {
        public string BootstrapServers { get; set; } = default!;
        public string GroupId { get; set; } = default!;
        public string AutoOffsetReset { get; set; }
        public bool EnableAutoCommit { get; set; }
        public int MaxPollIntervalMs { get; set; }
    }
}
