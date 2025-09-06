using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Command.MediaEffectSummary
{
    public class MediaEffectPromptCommand
    {
        public Guid PostId { get; set; }
        public List<int> Sentiments { get; set; }
    }
}
