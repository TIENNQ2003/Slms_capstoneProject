import React from 'react';
import { useQuery } from '@tanstack/react-query';
import axiosInstance from '../../../configs/AxiosConfig';
import { useFilterContext } from '../MaterialComponent/StatisticFilterContext';
import { Table, Spin } from 'antd';
import type { ColumnsType } from 'antd/es/table';

const sentimentLabelMap: Record<number, string> = {
  0: 'Tích cực',
  1: 'Tiêu cực',
  2: 'Trung lập',
};

export default function PostSentimentTable() {
  const { filter } = useFilterContext();

  const { data = [], isLoading } = useQuery({
    queryKey: ['post-sentiment-by-date', filter],
    queryFn: async () => {
      const res = await axiosInstance.get(
        '/Statistics/post-sentiment-by-date',
        {
          params: filter,
        }
      );

      const result = res.data?.data?.data;
      return Array.isArray(result) ? result : [];
    },
  });

  const tableData = Array.isArray(data)
    ? data.map((item: any, index: number) => {
        const counts: Record<string, number> = {
          'Tích cực': 0,
          'Tiêu cực': 0,
          'Trung lập': 0,
        };

        if (Array.isArray(item.sentiments)) {
          item.sentiments.forEach((s: any) => {
            if (
              s &&
              typeof s.sentimentType === 'number' &&
              typeof s.totalPosts === 'number'
            ) {
              const label = sentimentLabelMap[s.sentimentType];
              if (label) {
                counts[label] = s.totalPosts;
              }
            }
          });
        }

        return {
          key: index,
          date: new Date(item.date).toLocaleDateString(),
          positive: counts['Tích cực'],
          neutral: counts['Trung lập'],
          negative: counts['Tiêu cực'],
          total:
            typeof item.totalPostByDate === 'number' ? item.totalPostByDate : 0,
        };
      })
    : [];

  const columns: ColumnsType<any> = [
    {
      title: 'Ngày',
      dataIndex: 'date',
      key: 'date',
    },
    {
      title: 'Tích cực',
      dataIndex: 'positive',
      key: 'positive',
    },
    {
      title: 'Trung lập',
      dataIndex: 'neutral',
      key: 'neutral',
    },
    {
      title: 'Tiêu cực',
      dataIndex: 'negative',
      key: 'negative',
    },
    {
      title: 'Tổng',
      dataIndex: 'total',
      key: 'total',
    },
  ];

  return (
    <div
      style={{
        backgroundColor: '#fff',
        padding: 24,
        borderRadius: 8,
        boxShadow: '0 2px 8px rgba(0,0,0,0.05)',
      }}
    >
      <h3 style={{ marginBottom: 16 }}>Bảng thống kê cảm xúc bài viết</h3>

      {isLoading ? (
        <Spin />
      ) : (
        <Table
          columns={columns}
          dataSource={tableData}
          pagination={{ pageSize: 10 }}
          bordered
        />
      )}
    </div>
  );
}
