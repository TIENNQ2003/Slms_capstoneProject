using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.ViewModel.Objects.SecurityObjectId
{
    public class TikTokUserInfoResponse
    {
        public UserInfo userInfo { get; set; }

        public class UserInfo
        {
            public User user { get; set; }

            public class User
            {
                public string secUid { get; set; }
            }
        }
    }
}
