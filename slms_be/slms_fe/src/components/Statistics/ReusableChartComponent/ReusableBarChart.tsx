import React, { useCallback, useEffect, useMemo, useState } from 'react';
import { Card, Spin, Alert } from 'antd';
import { Column } from '@ant-design/plots';
import axiosInstance from '../../../configs/AxiosConfig';
import {
  BarChartDataItem,
  ReusableBarChartProps,
} from '../../../types/statistic/interface/statistic.interface';
import { AIInsightModal } from '../AIinsightModal/AIInsightModal';
import { useFilterContext } from '../MaterialComponent/StatisticFilterContext';

// Platform color mapping
const PLATFORM_COLORS: Record<string, string> = {
  tiktok: '#000000',
  facebook: '#1877F2',
  youtube: '#FF0000',
  instagram: '#E4405F',
  twitter: '#1DA1F2',
  linkedin: '#0A66C2',
  telegram: '#26A5E4',
  zalo: '#0180C7',
  website: '#06b6d4',
  // Default color for unknown platforms
  default: '#06b6d4',
};

// Helper function to get platform color
const getPlatformColor = (platform: string): string => {
  const normalizedPlatform = platform.toLowerCase().trim();
  return PLATFORM_COLORS[normalizedPlatform] || PLATFORM_COLORS.default;
};

// Custom hook for data fetching
const useBarChartData = (apiUrl: string, filter: any) => {
  const [data, setData] = useState<BarChartDataItem[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const fetchData = useCallback(async () => {
    if (!apiUrl) return;

    try {
      setLoading(true);
      setError(null);

      const response = await axiosInstance.get(apiUrl, { params: filter });

      const fetchedData = response.data.data || [];

      setData(fetchedData);
    } catch (error) {
      console.error('Error fetching bar chart data:', error);
      setError('Không thể tải dữ liệu. Vui lòng thử lại.');
    } finally {
      setLoading(false);
    }
  }, [apiUrl, filter]);

  useEffect(() => {
    fetchData();
  }, [fetchData]);

  return { data, loading, error, refetch: fetchData };
};

// Memoized Chart Component using Ant Design Plots
const ChartComponent = React.memo<{ data: BarChartDataItem[] }>(({ data }) => {
  const config = useMemo(
    () => ({
      data,
      xField: 'platform',
      yField: 'totalPosts',
      height: 300,
      columnWidthRatio: 0.6,
      // Tùy chỉnh màu sắc cho từng thanh bar
      color: ({ platform }: { platform: string }) => getPlatformColor(platform),
      // Tùy chỉnh label
      label: {
        position: 'top' as const,
      },

      animation: {
        appear: {
          animation: 'scale-in-y',
          duration: 600,
          easing: 'ease-out',
        },
      },
      // Tooltip
      tooltip: {
        title: 'Nền tảng',
        formatter: (datum: any) => ({
          name: 'Số lượng bài viết',
          value: datum.totalPosts?.toLocaleString() || '0',
        }),
      },
      // Hover effect
      state: {
        active: {},
      },
      // Interactions
      interactions: [
        { type: 'element-highlight-by-x' },
        { type: 'active-region' },
      ],
      // Meta info for each field
      meta: {
        platform: {
          alias: 'Nền tảng',
        },
        totalPosts: {
          alias: 'Số lượng bài viết',
          formatter: (value: number) => value?.toLocaleString() || '0',
        },
      },
    }),
    [data]
  );

  if (data.length === 0) {
    return (
      <div className="chart-empty-state">
        <Alert
          message="Không có dữ liệu"
          description="Không có dữ liệu để hiển thị biểu đồ"
          type="info"
          showIcon
        />
      </div>
    );
  }

  return (
    <div className="chart-container">
      <Column {...config} />
    </div>
  );
});

ChartComponent.displayName = 'ChartComponent';

// Main Component
export default function ReusableBarChart({
  title,
  apiUrl,
}: ReusableBarChartProps) {
  const [aiVisible, setAiVisible] = useState(false);
  const { filter } = useFilterContext();
  const { data, loading, error, refetch } = useBarChartData(apiUrl, filter);

  const handleAIModalToggle = useCallback(() => {
    setAiVisible((prev) => !prev);
  }, []);

  const chartContent = useMemo(() => <ChartComponent data={data} />, [data]);

  // Error state
  if (error) {
    return (
      <Card title={title}>
        <Alert
          message="Lỗi tải dữ liệu"
          description={error}
          type="error"
          showIcon
          action={
            <button onClick={refetch} className="retry-button">
              Thử lại
            </button>
          }
        />
      </Card>
    );
  }

  return (
    <Card
      title={title}
      loading={loading}
      extra={
        <AIInsightModal
          visible={aiVisible}
          onClose={handleAIModalToggle}
          dataForAI={data}
          ChartComponent={chartContent}
        />
      }
      className="reusable-bar-chart-card"
    >
      {loading ? (
        <div className="chart-loading">
          <Spin size="large" />
        </div>
      ) : (
        chartContent
      )}
    </Card>
  );
}
