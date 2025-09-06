namespace SLMS.Domain.ViewModel.TopicDataUsages
{
    public class TopicDataConsumeViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public DateTime CreatedDate { get; set; }
        public double UsedDataInMb { get; set; }
        public DateTime? LastUpdatedDate { get; set; }
    }
}

