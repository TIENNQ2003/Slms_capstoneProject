import { TopicData } from '../../../types/statistic/interface/statistic.interface';
import { ProgressSummaryCard } from '../ReusableChartComponent/ProgressSummaryCard';

export default function PostTopicSummary() {
  return (
    <ProgressSummaryCard<TopicData>
      title="Tổng lượng thu thập theo chuyên đề"
      apiUrl="/Statistics/posts-by-topic"
      dataMapper={(data) =>
        data.map((item) => ({
          label: item.topicName,
          totalPostCount: item.totalPostCount,
        }))
      }
    />
  );
}
