using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.ViewModel.Users.SignUp
{
    public class MailboxLayerResponse
    {
        public bool FormatValid { get; set; }
        public bool SmtpCheck { get; set; }
        public bool CatchAll { get; set; }
        public bool Disposable { get; set; }
        public bool Free { get; set; }
        public string DidYouMean { get; set; }

    }
}
