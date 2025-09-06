using MediatR;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Command.Users
{
    public class ResetPasswordCommand : IRequest<ResponseViewModel>
    {
        [Required]
        public Guid Id { get; set; }
    }
}
