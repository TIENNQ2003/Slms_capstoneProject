using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Crawler.Helper.Url
{
    public class LinkHelper
    {
        public static string GetLastSegment(string url)
        {
            var uri = new Uri(url);
            var segments = uri.Segments;
            return segments.Last().TrimEnd('/');
        }

        public static string GetFacebookGraphApiToGetFacebookIdLink(string url, string accessToken)
        {
            string identifier = GetLastSegment(url);
            return $"https://graph.facebook.com/{identifier}?access_token={accessToken}";
        }
    }
}
