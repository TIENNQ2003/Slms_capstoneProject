using SLMS.AI.Command.PostPromptCommand;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.AI.Helper.Constant.SentimentPostPrompt
{
    public class GeminiPostPrompt
    {
        public static string BuildSentimentPrompt(string template, List<PostPromptCommand> posts)
        {
            var dataSb = new StringBuilder();

            foreach (var post in posts)
            {
                if (!string.IsNullOrWhiteSpace(post.Content))
                {
                    dataSb.AppendLine($"{post.Id}: {post.Content}");
                }
            }
            return template.Replace("{htmlContent}", dataSb.ToString().Trim());
        }
    }
}