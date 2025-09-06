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
    public class UpdateUserCommand: IRequest<ResponseViewModel>
    {
        [Required]
        public Guid Id { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        public string Password { get; set; }
        [Required]
        [RegularExpression(@"^(0\d{9}|\+84\d{9})$", ErrorMessage = "Số điện thoại không hợp lệ!")]
        public string Phone { get; set; }
        [Required]
        public string FullName { get; set; }
        public string Address { get; set; }
        //public bool? IsAdmin { get; set; }
        //public bool IsActive { get; set; }
    }
}
