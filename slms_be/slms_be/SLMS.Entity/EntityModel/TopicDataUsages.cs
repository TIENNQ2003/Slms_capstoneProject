using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SLMS.Entity.EntityModel
{
    [Table("TopicDataUsages")]
    public class TopicDataUsages : EntityBase
    {
        public double UsedDataInMb { get; set; }
        [Required]
        public Guid TopicId { get; set; }
        public virtual Topics Topic { get; set; }
    }
}

