using System;

namespace SLMS.Domain.ViewModel.Statistics
{
    public class TotalPostsAndCommentsViewModel
    {

        public DateTime Date { get; set; }
        public int TotalPosts { get; set; }
        public int TotalComments { get; set; }
        public int TotalReach { get; set; }
        public int PositiveMentions { get; set; }
        public int NegativeMentions { get; set; }
        public int SocialMentions { get; set; }
        public int NonSocialMentions { get; set; }
        public int SocialReach { get; set; }
        public int NonSocialReach { get; set; }
        public int TotalReactions { get; set; }
        public int UserGeneratedContent { get; set; }
        public decimal AVE { get; set; }

        public decimal AveragePresenceScore { get; set; }

        public List<DailyStatViewModel> DailyStats { get; set; } = new List<DailyStatViewModel>();
    }

    public class DailyStatViewModel
    {
        public string Date { get; set; }
        public int TotalPosts { get; set; }
        public int TotalComments { get; set; }
        public int TotalReach { get; set; }
        public int TotalReactions { get; set; }
        public int PositiveMentions { get; set; }
        public int NegativeMentions { get; set; }
        public int SocialMentions { get; set; }
        public int NonSocialMentions { get; set; }
        public int UserGeneratedContent { get; set; }

        public decimal AVE { get; set; }

        public decimal AveragePresenceScore { get; set; }


    }
} 