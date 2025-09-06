import { useState } from 'react';
import { PostByDateData } from '../../../types/statistic/interface/statistic.interface';
import { ReusableLineChart } from '../ReusableChartComponent/ReusableLineChart';

export default function PostByDateLineChart() {
  const [selectedPlatform, setSelectedPlatform] = useState<string>('So sánh');

  const handlePlatformChange = (value: string) => {
    setSelectedPlatform(value);
  };

  const dataMapper = (data: PostByDateData[] | null | undefined) => {
    const safeData = Array.isArray(data) ? data : [];
    const xAxis = safeData.map((item) => item.date.substring(0, 10));

    if (selectedPlatform === 'Tất cả') {
      return {
        xAxis,
        series: [
          {
            data: safeData.map((item) => item.totalPosts),
            label: 'Tổng số bài viết',
          },
        ],
      };
    }

    if (selectedPlatform === 'So sánh') {
      const platforms = ['Facebook', 'Tiktok', 'Youtube'];
      const colors = ['#1890ff', '#52c41a', '#f5222d'];

      const series = platforms.map((platform, index) => ({
        data: safeData.map((item) => {
          const platformData = item.platforms?.find(
            (p) => p.platform === platform
          );
          return platformData ? platformData.postCount : 0;
        }),
        label: platform,
        color: colors[index],
      }));

      return { xAxis, series };
    }

    // 1 nền tảng cụ thể
    return {
      xAxis,
      series: [
        {
          data: safeData.map((item) => {
            const platformData = item.platforms?.find(
              (p) => p.platform === selectedPlatform
            );
            return platformData ? platformData.postCount : 0;
          }),
          label: selectedPlatform,
        },
      ],
    };
  };

  return (
    <ReusableLineChart<PostByDateData>
      apiUrl="/Statistics/posts-by-date"
      title="Số lượng bài viết theo ngày"
      selectedPlatform={selectedPlatform}
      onPlatformChange={handlePlatformChange}
      dataMapper={dataMapper}
    />
  );
}
