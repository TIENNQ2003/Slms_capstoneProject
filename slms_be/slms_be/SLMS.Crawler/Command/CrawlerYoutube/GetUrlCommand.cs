using MediatR;
using SLMS.Crawl.ViewModel.CrawlerYoutube.Comment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Crawler.Command.CrawlerYoutube
{
    public class GetUrlCommand: IRequest<List<CommentYoutubeViewModel>>
    {
        public Guid PostId { get; set; }
    }
}
