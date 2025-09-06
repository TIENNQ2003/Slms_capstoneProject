using MediatR;
using SLMS.Domain.ViewModel;
using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Command.Auth.SignUp
{
    public class RequestOtpCommand : IRequest<ResponseViewModel>
    {
        public string Email { get; set; }
        public string FullName { get; set; }
        public string? Password { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? ImageUrl { get; set; }
        public AuthProvider Provider { get; set; }


    }
}
