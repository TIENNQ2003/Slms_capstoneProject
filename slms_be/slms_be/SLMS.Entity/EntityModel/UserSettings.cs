using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SLMS.Entity.EntityModel;

namespace SLMS.Entity.EntityModel
{
    [Table("UserSettings")]
    public class UserSettings : EntityBase
    {
        public string? Value { get; set; }
        public Guid? SystemUserSettingId { get; set; }
        public virtual SystemUserSettings? SystemUserSettings { get; set; }
    }
}