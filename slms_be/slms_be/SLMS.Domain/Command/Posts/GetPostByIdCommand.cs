using MediatR;
using SLMS.Domain.ViewModel;
using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Command.Posts
{
    public class GetPostByIdCommand:IRequest<ResponseViewModel>
    {
        [Required]
        public Guid Id { get; set; }
    }
}
