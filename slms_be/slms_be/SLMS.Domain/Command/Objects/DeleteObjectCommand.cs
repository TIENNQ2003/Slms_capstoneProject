using MediatR;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Command.Objects
{
    public class DeleteObjectCommand : IRequest<ResponseViewModel>
    {
        public Guid Id { get; set; }
    }
}
