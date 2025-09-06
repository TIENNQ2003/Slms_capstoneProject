using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Command.ExportPdf
{
   public class ExportPdfCommand : IRequest<byte[]>
    {
        public string HtmlContent { get; set; }
    }
}

