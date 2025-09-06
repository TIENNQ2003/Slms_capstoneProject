using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Crawler.ViewModel.Objects
{
    public class ObjectViewModel
    {
        [Required]
        public Guid Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Url { get; set; }
        public Platform ObjectPlatform { get; set; }
        public string Type { get; set; }
        public DateTime CreatedDate { get; set; }
        [Required]
        public bool IsActive { get; set; }
    }
}
