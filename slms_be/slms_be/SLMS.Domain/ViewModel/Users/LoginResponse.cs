using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.ViewModel.Users
{
    public class LoginResponse
    {
        public string AccessToken { get; set; }

        public string Email { get; set; }

        public Guid Id { get; set; }

        public string role { get; set; }

        public int? IsAdmin { get; set; }
    }
}
