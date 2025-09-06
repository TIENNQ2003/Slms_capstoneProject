using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Entity.EntityModel
{
    [Table("Objects")]
    public class Objects :EntityBase
    {
        public Guid UserId { get; set; }
        [Required]
        public string Name {  get; set; }
        [Required]
        public string Url {  get; set; }
        public string? OriginId { get; set; }
        public string? SecObjectId { get; set; }
        public  Platform ObjectPlatform {  get; set; }
        public string Type {  get; set; }
        public virtual ICollection<Posts> Posts { get; set; }
        public virtual ICollection<TopicObjects> TopicObjects { get; set; }
        public virtual Users User { get; set; }
    }
}
