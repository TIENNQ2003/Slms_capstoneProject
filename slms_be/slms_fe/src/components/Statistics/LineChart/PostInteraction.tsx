import { useEffect, useState } from 'react';
import { Card, Spin, Empty, Alert } from 'antd';
import { Line } from '@ant-design/plots';
import axiosInstance from '../../../configs/AxiosConfig';
import SectionTitleWithNumber from '../MaterialComponent/SectionTitleWithNumber';
import { useFilterContext } from '../MaterialComponent/StatisticFilterContext';
import { InteractionData } from '../../../types/statistic/interface/statistic.interface';

export default function PostInteractionLineChartByDate() {
  const [chartData, setChartData] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const { filter } = useFilterContext();

  useEffect(() => {
    setLoading(true);
    setError(null);

    axiosInstance
      .get('/Statistics/post-interactions-by-date', { params: filter })
      .then((res) => {
        const fetchedData: InteractionData[] = Array.isArray(res.data.data)
          ? res.data.data
          : [];

        const transformedData = fetchedData.flatMap((item) => [
          {
            date: new Date(item.date).toLocaleDateString('vi-VN', {
              day: '2-digit',
              month: '2-digit',
            }),
            value: item.totalReactions,
            category: 'Lượt Thích',
          },
          {
            date: new Date(item.date).toLocaleDateString('vi-VN', {
              day: '2-digit',
              month: '2-digit',
            }),
            value: item.totalComments,
            category: 'Bình Luận',
          },
          {
            date: new Date(item.date).toLocaleDateString('vi-VN', {
              day: '2-digit',
              month: '2-digit',
            }),
            value: item.totalReshares,
            category: 'Chia Sẻ',
          },
        ]);

        setChartData(transformedData);
      })
      .catch(() => {
        setError('Không thể tải dữ liệu từ server. Vui lòng thử lại sau.');
      })
      .finally(() => setLoading(false));
  }, [filter]);

  const config = {
    data: chartData,
    xField: 'date',
    yField: 'value',
    seriesField: 'category',
    smooth: true,
    height: 400,
    lineStyle: { lineWidth: 3 },
    color: ['#6366F1', '#F59E0B', '#10B981'],
    point: {
      size: 5,
      shape: 'circle',
      style: {
        stroke: '#fff',
        lineWidth: 2,
      },
    },
    legend: { position: 'top' },
    tooltip: { showMarkers: true, shared: true },
  };

  return (
    <>
      <SectionTitleWithNumber number={3} text="Biểu đồ tương tác theo ngày" />
      <Card
        style={{
          marginBottom: 24,
          borderRadius: '16px',
          boxShadow: '0 8px 32px rgba(0, 0, 0, 0.06)',
          border: '1px solid #F3F4F6',
          background: 'linear-gradient(135deg, #FFFFFF 0%, #F9FAFB 100%)',
        }}
      >
        {loading ? (
          <div style={{ textAlign: 'center', padding: 40 }}>
            <Spin tip="Đang tải dữ liệu..." />
          </div>
        ) : error ? (
          <Alert type="error" message={error} showIcon />
        ) : chartData.length === 0 ? (
          <Empty description="Không có dữ liệu để hiển thị" />
        ) : (
          <Line {...config} />
        )}
      </Card>
    </>
  );
}
