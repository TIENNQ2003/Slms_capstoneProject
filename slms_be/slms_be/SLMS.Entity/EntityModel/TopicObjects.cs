using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Entity.EntityModel
{
    [Table("TopicObjects")]
    public class TopicObjects :EntityBase
    {
        [Required]
        public Guid ObjectId { get; set; }
        [Required]
        public Guid TopicId { get; set; }
        public virtual Objects Object { get; set; }
        public virtual Topics Topic { get; set; }
    }
}
