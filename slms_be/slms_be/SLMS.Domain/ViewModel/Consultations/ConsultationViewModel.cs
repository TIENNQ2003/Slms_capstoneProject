using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.ViewModel.Consultations
{
    public class ConsultationViewModel
    {
        [Required]
        public Guid Id {  get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string PhoneNumber { get; set; }

        public string FullName { get; set; }

        public string DetailDemand {  get; set; }

        public string Position { get; set; }

        public string Company { get; set; }

        public DateTime CreatedDate {  get; set; }

        public bool isSupported { get; set; }


    }
}
