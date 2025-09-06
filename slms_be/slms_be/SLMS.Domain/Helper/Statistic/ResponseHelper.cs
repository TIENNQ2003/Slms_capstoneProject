using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Helper.Statistic
{
    public static class ResponseHelper
    {
        public static List<T> ExtractData<T>(this ResponseViewModel response)
        {
            return response.Data is List<T> list ? list : new List<T>();
        }

    }
}
