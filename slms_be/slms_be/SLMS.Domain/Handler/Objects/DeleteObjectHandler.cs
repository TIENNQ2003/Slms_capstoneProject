using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SLMS.Domain.Command.Objects;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.CrawlerTiktok;
using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Implementation;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.Objects
{
    public class DeleteObjectHandler : ObjectBaseHandler, IRequestHandler<DeleteObjectCommand, ResponseViewModel>
    {
        public DeleteObjectHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, IOptions<TiktokApiSettings> tiktokApiSettings, HttpClient httpClient) : base(unitOfWork, httpContext, tiktokApiSettings, httpClient)
        {
        }

        public async Task<ResponseViewModel> Handle(DeleteObjectCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var checkObject = await CheckObjectExistByID(request.Id);
                if (!checkObject)
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "404",
                        Message = "Đối tượng không tồn tại",
                        Data = request
                    };
                }
                var ObjectToDelete = await _unitOfWork.Object.GetById(request.Id);
                if (ObjectToDelete != null)
                {
                    var topicToCheck = await _unitOfWork.Topic.GetQueryable()
                .FirstOrDefaultAsync(x => x.Status == StatusCrawling.Running && x.UserId == ObjectToDelete.UserId);
                    if (topicToCheck != null)
                    {
                        return new ResponseViewModel
                        {
                            StatusCode = "400",
                            Message = "Bạn không thể xóa vì dữ liệu đang được thu thập",
                            Data = request
                        };
                    }
                    //update User
                    ObjectToDelete.IsActive = false;
                }
                var topicObjects =  _unitOfWork.TopicObject.GetQueryable(to => to.ObjectId == request.Id && to.IsActive).ToList();
                foreach (var obj in topicObjects)
                {
                    obj.IsActive = false;
                }
                _unitOfWork.TopicObject.Update(topicObjects);
                var result = await _unitOfWork.CommitAsync();
                var response = new ResponseViewModel();

                if (result > 0)
                {
                    response = new ResponseViewModel
                    {
                        StatusCode = "200",
                        Message = "Xóa thành công",
                        Data = request
                    };
                }
                else
                {
                    response = new ResponseViewModel
                    {
                        StatusCode = "400",
                        Message = "Xóa thất bại",
                        Data = request
                    };
                }

                return response;
            }
            catch (Exception ex)
            {
                // Gợi ý log lỗi tại đây nếu có ILogger
                return new ResponseViewModel
                {
                    StatusCode = "500",
                    Message = "Đã xảy ra lỗi hệ thống: " + ex.Message,
                    Data = request
                };
            }
        }
    }
}
