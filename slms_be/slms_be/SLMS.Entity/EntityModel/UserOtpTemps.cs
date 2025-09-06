using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Entity.EntityModel
{

    [Table("UserOtpTemps")]
   public class UserOtpTemps : EntityBase
    {
        //[Key]
        public string Email { get; set; }

        public string OTP { get; set; }

        public string? FullName {  get; set; }

        public string? Password { get; set; }

        public string? ImageUrl { get; set; }

        public AuthProvider Provider { get; set; } = AuthProvider.Local;

        public DateTime? ExpiredAt { get; set; } 

        public string? Address { get; set; }

        public string? Phone { get; set; }


    }
}
