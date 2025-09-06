using System.ComponentModel.DataAnnotations;

namespace SLMS.Domain.ViewModel.UserSettings
{
    public class UserSettingViewModel
    {
        [Required]
        public Guid Id { get; set; }
        
        [Required]
        public string Type { get; set; }
        
        public string Name {get; set;}
        
        public string? Content {get; set;}
        
        public string? Value {get; set;}
        
        public string? Description {get; set;}
        
        public bool? IsActive {get; set;}
    }
}
