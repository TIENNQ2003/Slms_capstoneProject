using SLMS.Entity.EntityModel;

namespace SLMS.AI.Helper.Constant.CalculateMediaEffect
{
    public static class CalculateMediaEffect
    {
        public static int GetMediaEffect(
    Platform platform,
    List<int> sentiments,
    int? viewCount,
    int? reactionCount,
    int? commentCount,
    int? shareCount = null,
    Dictionary<string, int>? reactionDetail = null)
        {
            int result = 0; // Very negative by default

            int views = viewCount ?? 0;
            int comments = commentCount ?? 0;
            int reactions = 0;
            int shares = 0;

            // Determine reactions and shares based on platform
            switch (platform)
            {
                case Platform.Facebook:
                    reactions = reactionDetail?.Values.Sum() ?? reactionCount ?? 0;
                    shares = shareCount ?? 0;
                    break;

                case Platform.Tiktok:
                    reactions = reactionCount ?? 0;
                    shares = shareCount ?? 0;
                    break;

                case Platform.Youtube:
                    reactions = reactionCount ?? 0;
                    shares = 0; // YouTube has no public share metric
                    break;

                default:
                    reactions = reactionCount ?? 0;
                    shares = shareCount ?? 0;
                    break;
            }

            // Calculate engagement rate based on available data
            double engagementRate;
            if (views > 0)
            {
                // Trường hợp có view: chuẩn công thức
                engagementRate = (reactions + comments + shares) / (double)views;
            }
            else
            {
                // Trường hợp không có view (Facebook thường gặp)
                // Dùng tổng reactions + comments + shares làm thước đo trực tiếp
                engagementRate = reactions + comments + shares;
            }

            return ClassifyMediaEffectByEngagementRate(
    platform,
    engagementRate,
    views,
    reactions,
    comments,
    shares
);
        }
        private static int ClassifyMediaEffectByEngagementRate(
    Platform platform,
    double engagementRate,
    int views,
    int reactions,
    int comments,
    int shares)
        {
            if (views > 0)
            {
                // --- Case 1: Có view, dùng engagement rate ---
                double viralThreshold = platform switch
                {
                    Platform.Youtube => 0.05,   // 5%
                    Platform.Tiktok => 0.10,   // 10%
                    Platform.Facebook => 0.10,  // 10%
                    _ => 0.10
                };

                if (engagementRate >= viralThreshold)
                    return 4; // Very High
                else if (engagementRate >= viralThreshold * 0.6)
                    return 3; // High
                else if (engagementRate >= viralThreshold * 0.3)
                    return 2; // Medium
                else if (engagementRate > 0)
                    return 1; // Low
                else
                    return 0; // Very Low
            }
            else
            {
                // --- Case 2: Không có view, fallback sang engagement score ---
                int engagementScore = reactions + comments + shares;

                if (engagementScore >= 1000)
                    return 4; // Very High
                else if (engagementScore >= 500)
                    return 3; // High
                else if (engagementScore >= 100)
                    return 2; // Medium
                else if (engagementScore > 0)
                    return 1; // Low
                else
                    return 0; // Very Low
            }
        }
    }
}

