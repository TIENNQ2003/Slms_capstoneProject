namespace SLMS.Domain.ViewModel.TopicDataUsages
{
    public class UserDataConsumeViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public int TotalTopics { get; set; }
        public double UsedDataInMb { get; set; }
        public string Phone { get; set; }
    }
}

