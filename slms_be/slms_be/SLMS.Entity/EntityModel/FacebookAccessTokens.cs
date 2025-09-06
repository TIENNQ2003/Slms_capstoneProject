using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Entity.EntityModel
{
    [Table("FacebookAccessTokens")]
    public class FacebookAccessTokens :EntityBase
    {
        public string? Username {  get; set; }
        public string? AccessToken { get; set; }
        public bool? IsExpired {  get; set; }
        public DateTime? ExpiredDate { get; set;}
        public DateTime? StartedUseDate { get; set;}
    }
}
