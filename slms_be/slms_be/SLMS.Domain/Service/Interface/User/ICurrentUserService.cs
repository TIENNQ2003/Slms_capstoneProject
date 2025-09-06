using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Service.Interface.User
{
    public interface ICurrentUserService
    {
        string GetUserId();

        string GetRoleName();

    }
}
