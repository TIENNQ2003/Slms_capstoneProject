using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.ViewModel.Users.SignIn
{
   public class GoogleUserInfo
    {
        public string Sub { get; set; }
        public string Email { get; set; }
        public string Name { get; set; }
        public string Given_Name { get; set; }
        public string Family_Name { get; set; }
        public string Picture { get; set; }
        public string Locale { get; set; }

    }
}
