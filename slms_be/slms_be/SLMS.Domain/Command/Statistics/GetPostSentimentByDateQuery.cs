using MediatR;
using SLMS.Domain.ViewModel;
using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Command.Statistics
{
  public class GetPostSentimentByDateQuery : IRequest<ResponseViewModel>
    {
        public DateTime? FromDate { get; set; } = DateTime.UtcNow.Date.AddDays(-14);
        public DateTime? ToDate { get; set; } = DateTime.UtcNow.Date;

        public Guid? TopicId { get; set; }
    }


    public class PostSentimentByDateResponseViewModel
    {
        public DateTime FromDate { get; set; } = DateTime.UtcNow.Date.AddDays(-14);
        public DateTime ToDate { get; set; } = DateTime.UtcNow.Date;
        public int GrandTotalPosts { get; set; }
        public List<PostSentimentByDateDetailViewModel> Data { get; set; }
    }

    public class PostSentimentByDateDetailViewModel
    {
        public DateTime Date { get; set; }
        public int TotalPostByDate { get; set; }
        public List<SentimentCountViewModel> Sentiments { get; set; }
    }

    public class SentimentCountViewModel
    {
        public Sentiment SentimentType { get; set; }
        public int TotalPosts { get; set; }
    }
}
