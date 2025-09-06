
using SLMS.Entity.EntityModel;

namespace SLMS.AI.Helper.Constant.CalculateMediaCrisis
{
    public class CalculateMediaCrisis
    {
        public static MediaCrisis GetMediaCrisis(
            Platform platform,
            List<int> sentiments,
            int? viewCount,
            int? reactionCount,
            int? commentCount,
            int? reShareCount = null,
            Dictionary<string, int>? reactionDetail = null,
            int mediaEffectScore = 0)
        {
            if (sentiments == null || sentiments.Count == 0)
                return MediaCrisis.None;

            int views = viewCount ?? 0;
            int shares = reShareCount ?? 0;
            int analyzableComments = sentiments.Count;

            // 1. Negative sentiment ratio
            double negativeRatio = (double)sentiments.Count(s => s == 1) / analyzableComments;

            // 2. Share rate (fallback cho Facebook không có views)
            double shareRate = views > 0
                ? (double)shares / views
                : (platform == Platform.Facebook && shares > 0 ? 1.0 : 0);

            // 3. Angry rate (Facebook only)
            double angryRate = 0;
            if (platform == Platform.Facebook && reactionDetail != null)
            {
                int totalReactions = reactionDetail.Values.Sum();
                if (totalReactions > 0 && reactionDetail.TryGetValue("angry", out int angryCount))
                {
                    angryRate = (double)angryCount / totalReactions;
                }
            }

            // --- Thresholds ---
            const double CRISIS_NEGATIVE_RATIO = 0.6;
            const double WARNING_NEGATIVE_RATIO = 0.4;
            const double CRISIS_ANGRY_RATE = 0.15;
            const double WARNING_ANGRY_RATE = 0.075;
            const double CRISIS_SHARE_RATE = 0.05;   // nâng lên 5% để tránh false crisis
            const double WARNING_SHARE_RATE = 0.02;  // cảnh báo từ 2%

            // --- Crisis conditions ---
            bool isCrisis =
                negativeRatio >= 0.8 || // cực tiêu cực
                (negativeRatio >= CRISIS_NEGATIVE_RATIO &&
                 (angryRate >= CRISIS_ANGRY_RATE || shareRate >= CRISIS_SHARE_RATE));

            // --- Warning conditions ---
            bool isWarning =
                (negativeRatio >= WARNING_NEGATIVE_RATIO && negativeRatio < CRISIS_NEGATIVE_RATIO) ||
                (angryRate >= WARNING_ANGRY_RATE && angryRate < CRISIS_ANGRY_RATE) ||
                (shareRate >= WARNING_SHARE_RATE && shareRate < CRISIS_SHARE_RATE);

            // --- Apply media effect adjustment ---
            if (mediaEffectScore <= 2)
            {
                // Nếu mức độ lan tỏa thấp thì hạ 1 cấp (Crisis → Warning, Warning → None)
                if (isCrisis) return MediaCrisis.Warning;
                if (isWarning) return MediaCrisis.None;
            }
            else if (mediaEffectScore >= 4)
            {
                // Nếu lan tỏa rất cao thì Warning → Crisis
                if (isWarning) return MediaCrisis.Crisis;
            }

            return isCrisis ? MediaCrisis.Crisis :
                   isWarning ? MediaCrisis.Warning :
                   MediaCrisis.None;
        }
    }
}
