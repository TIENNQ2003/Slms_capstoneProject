using MediatR;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Posts;
using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Command.Posts
{
    public class GetPostsPaginationCommand : IRequest<PaginationSet<PostViewModel>>
    {
        public int PageIndex { get; set; }
        public int PageSize { get; set; }

        public string? SearchTitle { get; set; }

        public List<Guid>? TopicIds { get; set; }         
        public List<Guid>? ObjectIds { get; set; }         
        public List<Sentiment>? Sentiments { get; set; }  
        public List<MediaEffect>? MediaEffects { get; set; }
        public List<MediaCrisis>? MediaCrises { get; set; }
        public List<Platform>? Platforms { get; set; }     
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }

        public string? SortField { get; set; }
        public string? SortOrder { get; set; }
    }
}
