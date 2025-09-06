using System;
using System.Collections.Generic;

namespace SLMS.Domain.ViewModel.Statistics
{
    public class PostsByDateViewModel
    {
        public List<DateWithPlatforms> Dates { get; set; }
    }

    public class DateWithPlatforms
    {
        public DateTime Date { get; set; }
        public int TotalPosts { get; set; }
        public List<PlatformPostCount> Platforms { get; set; }
    }

    public class PostByDate
    {
        public DateTime Date { get; set; }
        public int TotalPosts { get; set; }
    }

    public class PostByDatePlatform
    {
        public DateTime Date { get; set; }
        public string Platform { get; set; }
        public int TotalPosts { get; set; }
    }
} 