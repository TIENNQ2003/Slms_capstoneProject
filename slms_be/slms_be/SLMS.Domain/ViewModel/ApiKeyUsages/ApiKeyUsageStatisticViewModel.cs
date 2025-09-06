using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.ViewModel.ApiKeyUsages
{
    public class ApiKeyUsageStatisticViewModel
    {
        public int? TotalUsedUnit { get; set; }
        public int? QuotaLimit { get; set; } 
        public Dictionary<string, int?> UsedPerEndpoint { get; set; } = new();
        public string? WarningMessage { get; set; }
    }

}
