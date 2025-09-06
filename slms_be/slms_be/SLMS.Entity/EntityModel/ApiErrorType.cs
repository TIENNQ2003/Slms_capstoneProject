using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Entity.EntityModel
{
    public enum ApiErrorType
    {
        CriticalError,    // Dừng tất cả (Gemini hết hạn)
        PlatformError     // Chỉ dừng platform đó (TikTok/YouTube/Facebook/Google hết hạn)
    }

}
