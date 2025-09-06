using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Entity.EntityModel
{
    [Table("TopicKeyWords")]
    public class TopicKeyWords :EntityBase
    {
        [Required]
        public Guid TopicId { get; set; }
        public string Keywords { get; set; }
        public virtual Topics Topic { get; set; }
    }
}
