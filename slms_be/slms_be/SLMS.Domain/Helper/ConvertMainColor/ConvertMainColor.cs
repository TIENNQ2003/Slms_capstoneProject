using SLMS.Domain.Command.ExportToPowerpoint;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Helper.ConvertMainColor
{
    public static class ConvertMainColor
    {
        public static string ToHex(MainColorType color)
        {
            return color switch
            {
                MainColorType.White => "#FFFDF9",
                MainColorType.Green => "#00c853",
                MainColorType.Blue => "#2196f3",
                MainColorType.Red => "#ff3d00",
                MainColorType.Black => "#000000",
                MainColorType.Yellow => "#ffeb3b",
                MainColorType.Orange => "#ff9800",
                MainColorType.Purple => "#9c27b0",
                _ => "#FFFDF9" // default fallback
            };
        }
    }
}
