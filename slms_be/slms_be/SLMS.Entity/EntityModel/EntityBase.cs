using SLMS.Entity.EntityBase;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Entity.EntityModel
{
    public class EntityBase : IEntityBase
    {
        [Key]
        public Guid Id { get ; set ; }
        [Required]
        public bool IsActive { get ; set ; }
        [Required]
        public DateTime CreatedDate { get ; set ; }
        public DateTime? UpdatedDate { get ; set ; }
        public DateTime? DeletedDate { get ; set ; }
        [Required]
        public Guid CreatedBy { get ; set ; }
        public Guid? UpdatedBy { get ; set ; }
        public Guid? DeletedBy { get ; set ; }
    }
}
