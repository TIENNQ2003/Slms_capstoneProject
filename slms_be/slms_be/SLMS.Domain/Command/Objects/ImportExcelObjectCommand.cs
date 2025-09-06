using MediatR;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Command.Objects
{
    public class ImportExcelObjectCommand : IRequest<ResponseViewModel>
    {
        public List<CreateObjectCommand> CreateObjects { get; set; }
    }
}
