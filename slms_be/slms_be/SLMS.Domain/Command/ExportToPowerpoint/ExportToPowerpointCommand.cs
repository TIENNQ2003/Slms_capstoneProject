using MediatR;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Command.ExportToPowerpoint
{
    public class ExportToPowerPointCommand : IRequest<ResponseViewModel>
    {
        public ExportPowerPointType Type { get; set; }
        public string TopicName { get; set; } 
        public bool IsTopic { get; set; }
        public string UserName { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public DateTime NowDate { get; set; }
        public int PostCount { get; set; }
        public int CommentCount { get; set; }
        public int ReactionCount { get; set; }

        public MainColorType? MainColorEnum { get; set; }
        public string? MainColorHex { get; set; } 

        public string? LogoBase64 { get; set; }
        public List<ChartImageRequest>? Charts { get; set; }
    }

    public enum ExportPowerPointType
    {
        GeneralAnalysis,
        PostAnalysis
    }

    public enum MainColorType
    {
        White = 0,        // #FFFDF9
        Green = 1,        // #00c853
        Blue = 2,         // #2196f3
        Red = 3,          // #ff3d00
        Black = 4,        // #000000
        Yellow = 5,       // #ffeb3b
        Orange = 6,       // #ff9800
        Purple = 7        // #9c27b0
    }

    public class ChartImageRequest
    {
        public string PlaceholderAltText { get; set; } = default!;
        public string Base64 { get; set; } = default!;
    }
}
