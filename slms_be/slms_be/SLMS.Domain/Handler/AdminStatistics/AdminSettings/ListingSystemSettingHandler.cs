using MediatR;
using Microsoft.Extensions.Options;
using SLMS.Domain.Command.AdminStatistics.AdminSettings;
using SLMS.Domain.Helper.Email;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.AdminStatistics.AdminSettings
{
    public class ListingSystemSettingHandler : AdminSettingBaseHandler, IRequestHandler<ListSystemSettingCommand, ResponseViewModel>
    {
        public ListingSystemSettingHandler(IUnitOfWork unitOfWork, IOptions<EmailApiSettings> emailApiSettings) : base(unitOfWork, emailApiSettings)
        {
        }

        public async Task<ResponseViewModel> Handle(ListSystemSettingCommand request, CancellationToken cancellationToken)
        {
            var settings = _unitOfWork.SystemUserSetting.GetQueryable()
                 .Where(x => x.IsActive
                     || x.Type.Equals("max_comment_per_post")
                     || x.Type.Equals("max_post_per_object")
                     || x.Type.Equals("max_post_per_crawl_topic")
                     ).ToList();

            return new ResponseViewModel
            {
                StatusCode = "200",
                Message = "Lấy thành công",
                Data = settings
            };
        }
    }
}
