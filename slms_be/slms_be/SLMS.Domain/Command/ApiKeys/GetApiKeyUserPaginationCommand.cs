using MediatR;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Command.ApiKeys
{
    public class GetApiKeyUserPaginationCommand: IRequest<PaginationSet<SLMS.Entity.EntityModel.ApiKeys>>
    {
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public Guid UserId { get; set; }
        public string? Platform { get; set; }
    }
}
