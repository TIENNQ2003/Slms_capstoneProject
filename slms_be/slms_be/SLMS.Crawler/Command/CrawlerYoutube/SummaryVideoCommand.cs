using MediatR;
using SLMS.Crawl.ViewModel.CrawlerYoutube;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Crawler.Command.CrawlerYoutube
{
    public class SummaryVideoCommand:IRequest<SummaryViewModel>
    {
        public string VideoLink { get; set; }
    }
}
