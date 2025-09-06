using System;
using System.Collections.Generic;

namespace SLMS.Domain.ViewModel.Statistics
{
    public class PostInteractionsByDateViewModel
    {
        public List<DateInteractionWithPlatforms> Dates { get; set; }
    }

    public class DateInteractionWithPlatforms
    {
        public DateTime Date { get; set; }
        public int TotalReactions { get; set; }
        public int TotalComments { get; set; }
        public int TotalReshares { get; set; }
        public List<PlatformInteractionCount> Platforms { get; set; }
    }

    public class PlatformInteractionCount
    {
        public string Platform { get; set; }
        public int TotalReactions { get; set; }
        public int TotalComments { get; set; }
        public int TotalReshares { get; set; }
    }
} 