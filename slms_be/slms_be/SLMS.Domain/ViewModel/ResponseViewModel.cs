using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace SLMS.Domain.ViewModel
{
    public class ResponseViewModel : IRequest<Unit>
    {
        public string StatusCode { get; set; }
        public string Message { get; set; }
        public Object Data { get; set; }
    }
}
