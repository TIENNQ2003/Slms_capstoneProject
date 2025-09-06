import { Card, Divider, Typography, Spin, Tooltip } from 'antd';
import { useQuery } from '@tanstack/react-query';
import { useFilterContext } from '../MaterialComponent/StatisticFilterContext';
import axiosInstance from '../../../configs/AxiosConfig';
import { AIInsightModal } from '../AIinsightModal/AIInsightModal';
import { ProgressSummaryCardProps } from '../../../types/statistic/interface/statistic.interface';

export function ProgressSummaryCard<T>({
  title,
  apiUrl,
  dataMapper,
}: ProgressSummaryCardProps<T>) {
  const { filter } = useFilterContext();

  const { data: rawData = [], isLoading } = useQuery({
    queryKey: ['progress-summary', apiUrl, filter],
    queryFn: async () => {
      const res = await axiosInstance.get(apiUrl, { params: filter });
      return Array.isArray(res.data.data) ? res.data.data : [];
    },
    staleTime: 5 * 60 * 1000,
  });

  const items = dataMapper(rawData);
  const total = items.reduce(
    (sum, item) => sum + (item.totalPostCount ?? 0),
    0
  );

  return (
    <Card
      title={
        <Typography.Title level={4} style={{ margin: 0, color: '#2c3e50' }}>
          {title}
        </Typography.Title>
      }
      extra={<AIInsightModal />}
      style={{
        width: '90%',
        borderRadius: 12,
        boxShadow: '0 4px 16px rgba(0,0,0,0.08)',
        background: 'linear-gradient(135deg, #f5f7fa 0%, #c3cfe2 100%)',
      }}
    >
      {isLoading ? (
        <Spin />
      ) : (
        <>
          <Typography.Text
            strong
            style={{
              fontSize: 16,
              display: 'block',
              marginBottom: 8,
              color: '#333',
            }}
          >
            Tổng cộng: {total.toLocaleString()} bài viết
          </Typography.Text>

          <Divider style={{ marginTop: 8, marginBottom: 16 }} />

          {items.map((item) => {
            const safeCount = item.totalPostCount ?? 0;
            const percent = total ? (safeCount / total) * 100 : 0;

            return (
              <div key={item.label} style={{ marginBottom: 20 }}>
                <div
                  style={{
                    display: 'flex',
                    justifyContent: 'space-between',
                    alignItems: 'center',
                    marginBottom: 6,
                  }}
                >
                  <Typography.Text
                    style={{
                      fontWeight: 600,
                      fontSize: 13,
                      color: '#2c3e50',
                    }}
                  >
                    {item.label}
                  </Typography.Text>

                  <Typography.Text style={{ fontSize: 12 }}>
                    {safeCount.toLocaleString()} bài viết ({percent.toFixed(1)}
                    %)
                  </Typography.Text>
                </div>

                <Tooltip
                  title={`${safeCount.toLocaleString()} bài viết (${percent.toFixed(
                    1
                  )}%)`}
                >
                  <div
                    style={{
                      background:
                        'linear-gradient(90deg, #667eea 0%, #764ba2 100%)',
                      height: 14,
                      borderRadius: 10,
                      boxShadow: '0 2px 6px rgba(0,0,0,0.1)',
                      width: `${percent}%`,
                      transition: 'all 0.4s ease-in-out',
                    }}
                    className="progress-bar-hover"
                  />
                </Tooltip>
              </div>
            );
          })}
        </>
      )}
    </Card>
  );
}
