using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Entity.EntityModel
{
   public class GmailToken
    {
        public Guid Id { get; set; }
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
        public string TokenType { get; set; }
        public long ExpiresInSeconds { get; set; }

        public string Email { get; set; } // Email associated with the token
        public DateTime IssuedUtc { get; set; }

    }
}
