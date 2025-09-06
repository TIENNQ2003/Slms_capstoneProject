using MediatR;
using SLMS.Domain.Service.Interface.CrawlerData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SLMS.Domain.ViewModel;
using SLMS.Domain.Command.CrawlerData;

namespace SLMS.Domain.Service.Implementation.CrawlerData
{
    public class CrawlerDataService :ICrawlerDataService
    {
        private readonly IMediator _mediator;

        public CrawlerDataService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<ResponseViewModel> CrawlerDateByTopicId(CrawlerDataCommand request)
        {
            try
            {
                return await _mediator.Send(request);
            }
            catch (Exception e)
            {
                throw new ArgumentException(e.ToString());
            }
        }
    }
}
