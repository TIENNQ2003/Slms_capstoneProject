using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SLMS.Entity.EntityModel;

namespace SLMS.Entity.EntityModel
{
    [Table("SystemUserSettings")]
    public class SystemUserSettings : EntityBase
    {
        [MaxLength(30, ErrorMessage = "Type must be less than 30 characters")]
        public string Type { get; set; }
        public string? Content { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public string? DefaultValue { get; set; }
        public virtual ICollection<UserSettings>? UserSettings { get; set; }
    }
}