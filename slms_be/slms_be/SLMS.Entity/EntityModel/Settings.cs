using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Entity.EntityModel
{
    [Table("Settings")]
    public class Settings : EntityBase
    {
        [MaxLength(30, ErrorMessage = "Type must be less than 30 characters")]
        public string Type { get; set; }
        public string Content { get; set; }
    }
}
