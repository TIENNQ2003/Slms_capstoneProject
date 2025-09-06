import { PieChart } from '@mui/x-charts/PieChart';
import { useEffect, useState } from 'react';
import { ReusablePieChartProps } from '../../../types/statistic/interface/statistic.interface';
import axiosInstance from '../../../configs/AxiosConfig';
import { Empty, Spin, Alert } from 'antd';
import { useFilterContext } from '../MaterialComponent/StatisticFilterContext';

export function ReusablePieChart<T>({
  apiUrl,
  title,
  dataMapper,
}: ReusablePieChartProps<T>) {
  const [data, setData] = useState<T[]>([]);
  const [loading, setLoading] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);

  const { filter } = useFilterContext();

  useEffect(() => {
    setLoading(true);
    setError(null);

    axiosInstance
      .get(apiUrl, { params: filter })
      .then((res) => {
        setData(res.data.data || []);
      })
      .catch(() => {
        setError('Không thể tải dữ liệu biểu đồ.');
        setData([]);
      })
      .finally(() => setLoading(false));
  }, [apiUrl, filter]);

  const pieData = dataMapper(data);

  return (
    <div
      style={{
        position: 'relative',
        marginBottom: 5,
        padding: 16,
        borderRadius: 16,
        border: '1px solid #F3F4F6',
        background: 'linear-gradient(135deg, #FFFFFF 0%, #F9FAFB 100%)',
        boxShadow: '0 8px 32px rgba(0, 0, 0, 0.06)',
      }}
    >
      <div style={{ fontSize: 16, fontWeight: 500, marginBottom: 12 }}>
        {title}
      </div>

      {loading ? (
        <div style={{ textAlign: 'center', padding: 40 }}>
          <Spin />
        </div>
      ) : error ? (
        <Alert message={error} type="error" showIcon />
      ) : pieData.length === 0 ? (
        <Empty description="Không có dữ liệu" />
      ) : (
        <PieChart
          series={[
            {
              highlightScope: { fade: 'global', highlight: 'item' },
              faded: { innerRadius: 30, additionalRadius: -30, color: 'gray' },
              data: pieData.map((item) => ({
                id: item.label,
                value: item.value,
                label: item.label,
              })),
            },
          ]}
          height={230}
        />
      )}
    </div>
  );
}
