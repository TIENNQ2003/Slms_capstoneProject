using MediatR;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Command.Objects
{
    public class GetObjectsPaginationCommand : IRequest<PaginationSet<ObjectViewModel>>
    {
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public List<int>? Platforms { get; set; }
        public string? Url { get; set; }
        public string? SearchName { get; set; }
    }
 

}
