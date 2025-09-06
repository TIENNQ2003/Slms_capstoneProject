using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using SLMS.Domain.Command.Report.Email;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.Report
{
    public class DeleteReportReceiverHandler : EmailSettingBaseHandler, IRequestHandler<DeleteReportReceiverCommand, ResponseViewModel>
    {
        public DeleteReportReceiverHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext)
           : base(unitOfWork, httpContext)
        {
        }

        public async Task<ResponseViewModel> Handle(DeleteReportReceiverCommand request, CancellationToken cancellationToken)
        {
            var currentUserId = GetCurrentUserId();
            var currentUserGuid = Guid.Parse(currentUserId);

            var receiver = await _unitOfWork.ReportReceiver
                .GetQueryable(r => r.UserId == currentUserGuid
                 && r.Email.ToLower() == request.Email.ToLower())
                .FirstOrDefaultAsync(cancellationToken);

            if (receiver == null)
            {
                return new ResponseViewModel
                {
                    StatusCode = "404",
                    Message = "Email không tồn tại hoặc đã bị xoá."
                };
            }

            receiver.IsActive = false;
            receiver.UpdatedDate = DateTime.UtcNow;

            await _unitOfWork.CommitAsync(cancellationToken);

            return new ResponseViewModel
            {
                StatusCode = "200",
                Message = "Đã xoá email khỏi danh sách nhận báo cáo."
            };
        }


    }
}
