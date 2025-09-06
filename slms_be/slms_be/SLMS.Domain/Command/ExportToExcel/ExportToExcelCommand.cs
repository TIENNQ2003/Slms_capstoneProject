using MediatR;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Command.ExportToExcel
{
    public class ExportToExcelCommand : IRequest<ResponseViewModel>
    {
        public string Title { get; set; }
        public List<object>? ListToExport { get; set; }
        public ExportType TargetType { get; set; }
    }
    public enum ExportType
    {
        ObjectList,
        TopicList,
        PostList,
    }
}
