using SLMS.Domain.Command.CrawlerData;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Posts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Service.Interface.CrawlerData
{
    public interface ICrawlerDataService
    {
        public Task<ResponseViewModel> CrawlerDateByTopicId(CrawlerDataCommand request);
    }
}
