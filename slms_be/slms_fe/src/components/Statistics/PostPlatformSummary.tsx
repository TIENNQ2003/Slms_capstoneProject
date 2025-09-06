import { Card, Typography, Divider, Tooltip, Progress, Space } from 'antd';
import {
  YoutubeOutlined,
  FacebookOutlined,
  GlobalOutlined,
  TikTokOutlined,
} from '@ant-design/icons';
import { useQuery } from '@tanstack/react-query';
import axiosInstance from '../../configs/AxiosConfig';
import { PlatformData } from '../../types/statistic/interface/statistic.interface';
import { useFilterContext } from './MaterialComponent/StatisticFilterContext';

const platformIconMap: Record<string, JSX.Element> = {
  Youtube: <YoutubeOutlined style={{ fontSize: 20 }} />,
  Facebook: <FacebookOutlined style={{ fontSize: 20 }} />,
  TikTok: <TikTokOutlined style={{ fontSize: 20 }} />,
  Website: <GlobalOutlined style={{ fontSize: 20 }} />,
};

const platformColorMap: Record<string, string> = {
  Youtube: '#FF0000',
  Facebook: '#1877F2',
  TikTok: '#1c1c1c',
  Website: '#00B09B',
  Other: '#8c8c8c',
};

const fetchPlatformData = async (filter: any): Promise<PlatformData[]> => {
  const res = await axiosInstance.get('/Statistics/post-platform', {
    params: filter,
  });
  return res.data.data || [];
};

export default function PostPlatformSummary() {
  const { filter } = useFilterContext();

  const { data = [], isLoading } = useQuery({
    queryKey: ['post-platform', filter],
    queryFn: () => fetchPlatformData(filter),
    staleTime: 1000 * 60 * 3,
  });

  const totalPosts = data.reduce(
    (sum, item) => sum + (item.totalPosts || 0),
    0
  );

  return (
    <Card
      title={
        <Typography.Title
          level={4}
          style={{ marginBottom: 0, color: '#2c3e50' }}
        >
          Tổng số bài đăng đề cập trên Mạng xã hội
        </Typography.Title>
      }
      bordered={false}
      style={{
        width: '100%',
        borderRadius: 12,
        boxShadow: '0 4px 16px rgba(0, 0, 0, 0.08)',
        background: '#f9f9f9',
      }}
    >
      <Typography.Text
        strong
        style={{
          fontSize: 16,
          color: '#2c3e50',
          marginBottom: 8,
          display: 'block',
        }}
      >
        {isLoading ? 'Đang tải...' : `${totalPosts.toLocaleString()} bài viết`}
      </Typography.Text>

      <Divider style={{ margin: '12px 0' }} />

      <Space direction="vertical" size="middle" style={{ width: '100%' }}>
        {data.map((item) => {
          const percent = totalPosts ? (item.totalPosts / totalPosts) * 100 : 0;

          const icon = platformIconMap[item.platform] || <TikTokOutlined />;

          const color =
            platformColorMap[item.platform] || platformColorMap.Other;

          return (
            <div key={item.platform}>
              <div
                style={{
                  display: 'flex',
                  justifyContent: 'space-between',
                  alignItems: 'center',
                  marginBottom: 6,
                }}
              >
                <div style={{ display: 'flex', alignItems: 'center', gap: 8 }}>
                  <span style={{ color: '#2c3e50' }}>{icon}</span>
                  <Typography.Text strong style={{ fontSize: 13 }}>
                    {item.platform}
                  </Typography.Text>
                </div>
                <Typography.Text style={{ fontSize: 12 }}>
                  {item.totalPosts.toLocaleString()} bài viết (
                  {percent.toFixed(1)}%)
                </Typography.Text>
              </div>

              <Tooltip
                title={`${item.totalPosts.toLocaleString()} bài viết (${percent.toFixed(
                  1
                )}%)`}
              >
                <Progress
                  percent={parseFloat(percent.toFixed(1))}
                  showInfo={false}
                  strokeColor={color}
                  trailColor="#e0e0e0"
                  strokeWidth={14}
                  style={{ borderRadius: 8 }}
                />
              </Tooltip>
            </div>
          );
        })}
      </Space>
    </Card>
  );
}
