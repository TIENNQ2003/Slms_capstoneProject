using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.ViewModel.Statistics
{
    public class PostSentimentByDateViewModal
    {
        public DateTime Date { get; set; }
        public Sentiment? SentimentType { get; set; }
        public int TotalPosts { get; set; }

    }
}
