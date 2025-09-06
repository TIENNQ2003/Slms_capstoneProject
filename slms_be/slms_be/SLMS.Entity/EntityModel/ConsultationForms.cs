using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Entity.EntityModel
{
    public class ConsultationForms : EntityBase
    {
        public string? Email { get; set; }

        public string? FullName { get; set; }

        public string? PhoneNumber { get; set; }

        public string? Company { get; set; }

        public string? Position { get; set; }

        public string? DetailDemand { get; set; }

        public bool  isSupported { get; set; }

        public ConsultationStatus? Status { get; set; }

    }
}
