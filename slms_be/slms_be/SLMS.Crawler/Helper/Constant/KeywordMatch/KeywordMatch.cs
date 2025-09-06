using System.Globalization;
using System.Text.RegularExpressions;
using System.Text;
using FuzzySharp;

namespace SLMS.Crawler.Helper.Constant.KeywordMatch
{
    public class KeywordMatch
    {
        public static bool IsFuzzyMatch(string title, List<string> keywordList, int threshold = 85)
        {
            var normalizedTitle = NormalizeText(title);

            foreach (var keyword in keywordList)
            {
                var normalizedKeyword = NormalizeText(keyword);
                int score = Fuzz.PartialRatio(normalizedTitle, normalizedKeyword);

                if (score >= threshold)
                    return true;
            }

            return false;
        }
        public static string NormalizeText(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            var normalized = text.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();

            foreach (var c in normalized)
            {
                var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(c);
                }
            }

            var noDiacritics = sb.ToString().Normalize(NormalizationForm.FormC);

            // Xóa khoảng trắng, ký tự đặc biệt, chuyển về chữ thường
            var simplified = Regex.Replace(noDiacritics, @"[^a-zA-Z0-9]", "").ToLowerInvariant();

            return simplified;
        }
    }
}
