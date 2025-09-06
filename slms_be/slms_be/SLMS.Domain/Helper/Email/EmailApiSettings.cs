using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Helper.Email
{
    public class EmailApiSettings
    {
        public string Host { get; set; } = default!;
        public string Port { get; set; } = default!;
        public string User { get; set; } = default!;
        public string Password { get; set; } = default!;
        public string From { get; set; } = default!;
        public string To { get; set; } = default!;

    }
}
