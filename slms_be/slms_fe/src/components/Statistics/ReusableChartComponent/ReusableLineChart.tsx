import { Line, TinyLine } from '@ant-design/charts';
import { useEffect, useState, useMemo } from 'react';
import { Card, Segmented } from 'antd';
import axiosInstance from '../../../configs/AxiosConfig';
import { ReusableLineChartProps } from '../../../types/statistic/interface/statistic.interface';
import { useFilterContext } from '../MaterialComponent/StatisticFilterContext';

const colorPalette = [
  '#FF6B6B',
  '#4ECDC4',
  '#45B7D1',
  '#96CEB4',
  '#FFEAA7',
  '#DDA0DD',
  '#98D8C8',
  '#F7DC6F',
];

export function ReusableLineChart<T>({
  apiUrl,
  title,
  dataMapper,
  selectedPlatform,
  onPlatformChange,
}: ReusableLineChartProps<T>) {
  const [data, setData] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);

  const { filter } = useFilterContext();

  useEffect(() => {
    fetchData();
  }, [apiUrl, filter, selectedPlatform]);

  const fetchData = async () => {
    try {
      setLoading(true);
      const response = await axiosInstance.get(apiUrl, {
        params: {
          ...filter,
          platform:
            selectedPlatform !== 'Tất cả' && selectedPlatform !== 'So sánh'
              ? selectedPlatform
              : undefined,
        },
      });
      const mapped = dataMapper(response.data.data);

      const formattedData = mapped.series.flatMap((s, idx) =>
        s.data.map((value, i) => ({
          date: mapped.xAxis[i],
          value,
          category: s.label ?? `Series ${idx + 1}`,
        }))
      );

      setData(formattedData);
    } catch (error) {
      console.error('Error fetching line chart data:', error);
    } finally {
      setLoading(false);
    }
  };

  const config = {
    data,
    xField: 'date',
    yField: 'value',
    seriesField: 'category',
    smooth: true,
    color: colorPalette,
    animation: true,
    point: {
      size: 4,
      shape: 'circle',
      style: {
        fill: '#fff',
        strokeWidth: 2,
      },
    },
    lineStyle: {
      lineWidth: 3,
      shadowColor: 'rgba(0,0,0,0.1)',
      shadowBlur: 4,
      shadowOffsetY: 2,
    },
    tooltip: {
      showMarkers: true,
    },
    legend: {
      position: 'top' as const,
    },
    padding: [40, 60, 40, 80],
  };

  // Dữ liệu sparkline chỉ lấy 1 series đầu tiên để minh họa
  const sparkData = useMemo(() => {
    if (data.length === 0) return [];
    const firstSeries = data.filter((d) => d.category === data[0].category);
    return firstSeries.map((d) => d.value);
  }, [data]);

  const sparkConfig = {
    data: sparkData,
    smooth: true,
    autoFit: true,
    height: 40,
    color: '#FF6B6B',
  };

  return (
    <Card
      title={title}
      extra={
        <div style={{ width: 120 }}>
          <TinyLine {...sparkConfig} />
        </div>
      }
    >
      <Segmented
        options={['Tất cả', 'Facebook', 'Tiktok', 'Youtube', 'So sánh']}
        value={selectedPlatform}
        onChange={(value) => onPlatformChange(value as string)}
        style={{ marginBottom: 16 }}
      />

      {data.length > 0 ? (
        <Line {...config} height={350} loading={loading} />
      ) : (
        <div
          style={{
            textAlign: 'center',
            padding: '60px 0',
            color: '#aaa',
            fontSize: '16px',
            fontStyle: 'italic',
          }}
        >
          Không có dữ liệu
        </div>
      )}
    </Card>
  );
}
