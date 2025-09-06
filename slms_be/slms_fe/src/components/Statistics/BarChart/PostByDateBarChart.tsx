import { useEffect, useState } from 'react';
import { Card } from 'antd';
import { BarChart } from '@mui/x-charts/BarChart';
import axiosInstance from '../../../configs/AxiosConfig';
import { PostByDateData } from '../../../types/statistic/interface/statistic.interface';
import { WithAIInsight } from '../AIinsightModal/WithAIInsight';

export default function PostByDateBarChart() {
  const [data, setData] = useState<PostByDateData[]>([]);

  useEffect(() => {
    axiosInstance
      .get('/Statistics/posts-by-date')
      .then((res) => setData(res.data.data))
      .catch((err) => console.error('Lỗi load dữ liệu:', err));
  }, []);

  const xAxisData = data.map((item) => item.date.substring(0, 10));
  const platforms = ['Facebook', 'Tiktok', 'Youtube'];

  const series = platforms.map((platform) => ({
    label: platform,
    data: data.map((item) => {
      const platformData = item.platforms?.find((p) => p.platform === platform);
      return platformData ? platformData.postCount : 0;
    }),
  }));

  return (
    <Card title="Diễn biến bài viết theo ngày">
      <WithAIInsight dataForAI={series}>
        <BarChart
          xAxis={[{ data: xAxisData, scaleType: 'band', label: 'Ngày' }]}
          series={series}
          height={400}
          layout="vertical"
        />
      </WithAIInsight>
    </Card>
  );
}
