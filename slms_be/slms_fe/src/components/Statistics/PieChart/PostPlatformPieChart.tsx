import { useEffect, useState } from 'react';
import { Spin, Typography } from 'antd';
import { PieChart } from '@mui/x-charts/PieChart';
import axiosInstance from '../../../configs/AxiosConfig';
import { PostByDateData } from '../../../types/statistic/interface/statistic.interface';
import { WithAIInsight } from '../AIinsightModal/WithAIInsight';

export default function PostPlatformPieChart() {
  const [data, setData] = useState<PostByDateData[]>([]);
  const [loading, setLoading] = useState<boolean>(false);

  useEffect(() => {
    fetchData();
  }, []);

  const fetchData = async () => {
    setLoading(true);
    try {
      const response = await axiosInstance.get('/Statistics/posts-by-date');
      setData(response.data.data);
    } catch (error) {
      console.error('Lỗi load dữ liệu:', error);
    } finally {
      setLoading(false);
    }
  };

  const platformTotal: Record<string, number> = {};

  data.forEach((item) => {
    item.platforms?.forEach((platform) => {
      platformTotal[platform.platform] =
        (platformTotal[platform.platform] || 0) + platform.postCount;
    });
  });

  const pieData = Object.entries(platformTotal).map(([platform, count]) => ({
    label: platform,
    value: count,
  }));

  if (loading) return <Spin />;

  return (
    <div style={{ marginBottom: 24 }}>
      <Typography.Title level={5} style={{ marginBottom: 16 }}>
        Tỉ trọng số bài viết theo nền tảng
      </Typography.Title>
      <WithAIInsight dataForAI={pieData}>
        <PieChart
          series={[
            {
              data: pieData,
              paddingAngle: 3,
              cornerRadius: 5,
            },
          ]}
          height={300}
          width={300}
        />
      </WithAIInsight>
    </div>
  );
}
