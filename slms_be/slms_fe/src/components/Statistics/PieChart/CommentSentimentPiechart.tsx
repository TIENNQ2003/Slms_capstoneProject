import React, { useEffect, useState } from 'react';
import { Spin, Card } from 'antd';
import { Pie } from '@ant-design/plots';
import axiosInstance from '../../../configs/AxiosConfig';
import { SentimentData } from '../../../types/statistic/interface/statistic.interface';
import { useFilterContext } from '../MaterialComponent/StatisticFilterContext';

// Map màu theo sentiment
const sentimentColorMap: Record<string, string> = {
  Positive: '#4caf50', // Xanh lá
  Negative: '#f44336', // Đỏ
  Neutral: '#9e9e9e', // Xám
};

const sentimentLabelMap: Record<string, string> = {
  Positive: 'Tích cực',
  Negative: 'Tiêu cực',
  Neutral: 'Trung tính',
};

export default function CommentSentimentPieChart() {
  const [data, setData] = useState<any[]>([]);
  const [loading, setLoading] = useState<boolean>(false);

  const { filter } = useFilterContext();

  useEffect(() => {
    fetchData();
  }, [filter]);

  const fetchData = async () => {
    setLoading(true);
    try {
      const response = await axiosInstance.get(
        '/Statistics/comment-sentiment',
        {
          params: filter,
        }
      );

      const fetchedData: SentimentData[] = Array.isArray(response.data.data)
        ? response.data.data
        : [];

      const totalComments = fetchedData.reduce(
        (sum, item) => sum + (item.totalComments || 0),
        0
      );

      const chartData = fetchedData.map((item) => ({
        type:
          sentimentLabelMap[item.commentSentimentType] ||
          item.commentSentimentType,
        value: item.totalComments,
        percent: totalComments ? item.totalComments / totalComments : 0,
        color: sentimentColorMap[item.commentSentimentType] || '#ccc',
      }));

      setData(chartData);
    } catch (error) {
      console.error('Lỗi khi load dữ liệu sentiment:', error);
      setData([]);
    } finally {
      setLoading(false);
    }
  };

  const config = {
    data,
    angleField: 'value',
    colorField: 'type',
    color: data.map((item) => item.color),
    radius: 0.9,
    label: {
      type: 'outer',
      content: '{name} {percentage}',
    },
    legend: {
      position: 'bottom',
    },
    interactions: [{ type: 'element-active' }],
  };

  return (
    <Card title="Biểu đồ cảm xúc bình luận" style={{ width: 500 }}>
      {loading ? <Spin /> : <Pie {...config} />}
    </Card>
  );
}
