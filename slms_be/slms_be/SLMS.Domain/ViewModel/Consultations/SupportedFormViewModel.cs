using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.ViewModel.Consultations
{
    public class SupportedFormViewModel
    {

        public Guid Id { get; set; }
        public string Email { get; set; }

        public string DetailDemand { get; set; }

        public ConsultationStatus Status { get; set; }

        public DateTime CreatedDate { get; set; }

      

    }
}
