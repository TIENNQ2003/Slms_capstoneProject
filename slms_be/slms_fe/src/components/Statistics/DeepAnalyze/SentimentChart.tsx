import React, { useEffect, useState } from 'react';
import { Card } from 'antd';
import { Area } from '@ant-design/plots';
import dayjs from 'dayjs';
import axiosInstance from '../../../configs/AxiosConfig';
import { useFilterContext } from '../MaterialComponent/StatisticFilterContext';

interface SentimentEntry {
  sentimentType: number;
  totalPosts: number;
}

interface ApiItem {
  date: string;
  sentiments: SentimentEntry[];
}

interface ChartPoint {
  date: string;
  sentiment: string;
  value: number;
}

const sentimentMap: Record<number, string> = {
  0: 'Tích cực',
  1: 'Trung lập',
  2: 'Tiêu cực',
};

const SentimentChart: React.FC = () => {
  const [chartData, setChartData] = useState<ChartPoint[]>([]);
  const { filter } = useFilterContext();

  const fetchData = async () => {
    try {
      const res = await axiosInstance.get(
        '/Statistics/post-sentiment-by-date',
        {
          params: filter,
        }
      );

      const raw: ApiItem[] = res.data.data.data;

      // Chuyển đổi sang dạng long format cho Ant Design Charts
      const transformed: ChartPoint[] = raw.flatMap((item) =>
        item.sentiments.map((s) => ({
          date: dayjs(item.date).format('DD MMM'),
          sentiment: sentimentMap[s.sentimentType],
          value: s.totalPosts,
        }))
      );

      setChartData(transformed);
    } catch (error) {
      console.error('Lỗi khi lấy dữ liệu sentiment:', error);
    }
  };

  useEffect(() => {
    fetchData();
  }, [filter]);

  const config = {
    data: chartData,
    xField: 'date',
    yField: 'value',
    seriesField: 'sentiment',
    smooth: true,
    areaStyle: ({ sentiment }: any) => {
      const gradientMap: Record<string, string> = {
        'Tích cực': 'l(270) 0:#4caf50 0.5:#00C49F 1:#00A693',
        'Trung lập': 'l(270) 0:#9e9e9e 0.5:#90A4AE 1:#78909C',
        'Tiêu cực': 'l(270) 0:#f44336 0.5:#FF4D4F 1:#E53E3E',
      };
      return { fill: gradientMap[sentiment] || '#ccc' };
    },
    color: ({ sentiment }: any) => {
      const colorMap: Record<string, string> = {
        'Tích cực': '#4caf50',
        'Trung lập': '#9e9e9e',
        'Tiêu cực': '#f44336',
      };
      return colorMap[sentiment] || '#ccc';
    },
    legend: {
      position: 'top' as const,
    },
    tooltip: {
      shared: true,
      showMarkers: true,
    },
    xAxis: {
      label: { autoRotate: false },
    },
    yAxis: {
      label: {
        formatter: (v: any) => `${v}`,
      },
    },
  };

  return (
    <Card
      title="Sắc thái bài viết"
      style={{ width: '100%', borderRadius: 8 }}
      bodyStyle={{ padding: 0 }}
    >
      <div style={{ padding: 24 }}>
        <Area {...config} />
      </div>
    </Card>
  );
};

export default SentimentChart;
