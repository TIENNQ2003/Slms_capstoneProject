// components/admin/statistics/RevenueLineChart.tsx
import React from 'react';
import { Line } from '@ant-design/charts';

interface RevenueLineChartProps {
  data: { period: string; totalRevenue: number }[];
}

const RevenueLineChart: React.FC<RevenueLineChartProps> = ({ data }) => {
  const config = {
    data,
    xField: 'period',
    yField: 'totalRevenue',
    height: 300,
    smooth: true,
    point: { size: 4 },
    tooltip: { showMarkers: true },
  };

  return <Line {...config} />;
};

export default RevenueLineChart;
