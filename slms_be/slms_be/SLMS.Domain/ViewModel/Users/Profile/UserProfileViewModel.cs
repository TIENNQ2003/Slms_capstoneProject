using MediatR;
using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.ViewModel.Users.Profile
{
    public class UserProfileViewModel : IRequest< ResponseViewModel>
    {
        public string Email { get; set; }
        public string Id { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public int? MaxCrawlTime { get; set; }
        public bool? IsFreeTrial { get; set; }
        public string? ImageUrl { get; set; }

        public bool? IsAdmin { get; set; }
        public AuthProvider Provider { get; set; }


    }
}
