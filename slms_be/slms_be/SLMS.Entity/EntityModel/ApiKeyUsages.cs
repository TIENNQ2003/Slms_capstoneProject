using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Entity.EntityModel
{
    public class ApiKeyUsages : EntityBase
    {
        public Guid ApiKeyId { get; set; }
        public string? Endpoint { get; set; }
        public int? UsedUnit { get; set; }
        public bool? IsActive { get; set; }

        public virtual ApiKeys? ApiKey { get; set; }
    }

}
