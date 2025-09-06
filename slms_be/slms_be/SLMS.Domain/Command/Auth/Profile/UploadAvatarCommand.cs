using MediatR;
using Microsoft.AspNetCore.Http;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Command.Auth.Profile
{
    public class UploadAvatarCommand : IRequest<ResponseViewModel>
    {
        public IFormFile File { get; set; }


    }
}
