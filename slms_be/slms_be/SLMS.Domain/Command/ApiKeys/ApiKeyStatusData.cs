using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Command.ApiKeys
{
    public class ApiKeyStatusData
    {
        public string MessageCode { get; set; }
        public string RequestId { get; set; }
        public string Status { get; set; }
        public string StatusCode { get; set; }
        public string Message { get; set; }
        public string ApiKeyId { get; set; }
        public object Result { get; set; }
    }
}
