using Microsoft.Extensions.Options;
using SLMS.Domain.Helper.Email;
using SLMS.Domain.Helper.PayOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.AdminStatistics.AdminSettings
{
    public class AdminSettingBaseHandler : BaseHandler
    {
        protected EmailApiSettings _emailApiSettings;
        public AdminSettingBaseHandler(IUnitOfWork unitOfWork, IOptions<EmailApiSettings> emailApiSettings) : base(unitOfWork)
        {
            _emailApiSettings = emailApiSettings.Value;
        }
        protected string Host => _emailApiSettings.Host;
        protected string Port => _emailApiSettings.Port;
        protected string User => _emailApiSettings.User;
        protected string Password => _emailApiSettings.Password;
        protected string From => _emailApiSettings.From;
        protected string To => _emailApiSettings.To;
    }
}
