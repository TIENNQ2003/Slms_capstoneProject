using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Entity.EntityModel
{
    public enum MediaCrisis
    {
        None,          // Không có khủng hoảng
        Warning,       // Có dấu hiệu bất thường (một số bình luận tiêu cực, từ khóa nhạy cảm)
        Crisis,        // Khủng hoảng rõ ràng (tẩy chay, tấn công ngôn từ, lan truyền mạnh)
    }
}
