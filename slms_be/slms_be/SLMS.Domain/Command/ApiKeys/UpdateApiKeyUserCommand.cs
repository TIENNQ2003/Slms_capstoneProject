using MediatR;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Command.ApiKeys
{
    public class UpdateApiKeyUserCommand : IRequest<ResponseViewModel>
    {
        public Guid Id { get; set; }
        public string ApiKey { get; set; }
    }
}
