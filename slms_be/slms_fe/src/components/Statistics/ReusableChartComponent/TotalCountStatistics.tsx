import React, { useEffect } from 'react';

import { StatisticCard } from '@ant-design/pro-components';
import { Progress, Statistic } from 'antd';
import CountUp from 'react-countup';

import TrendingUpIcon from '@mui/icons-material/TrendingUp';
import TrendingDownIcon from '@mui/icons-material/TrendingDown';
import { useFilterContext } from '../MaterialComponent/StatisticFilterContext';
import { useTotalStats } from '../../../hooks/useTotalStats';
import { TinyArea, TinyColumn } from '@ant-design/charts';
import { TotalStatsResponse } from '../../../types/statistic/interface/statistic.interface';

interface TotalCountStatisticProps {
  title: string;
  dataField: keyof TotalStatsResponse;
  icon?: React.ReactNode;
  onValueChange?: (val: number) => void;
  chartType?: 'area' | 'bar' | 'progress';
}

export const TotalCountStatistic: React.FC<TotalCountStatisticProps> = ({
  title,
  dataField,
  icon,
  onValueChange,
  chartType,
}) => {
  const { filter } = useFilterContext();
  const { current, lastWeek, chartData, isLoading } = useTotalStats(
    filter,
    dataField
  ); // ensure chartData: { date: string, value: number }[]

  const currentValue = current?.[dataField] ?? 0;
  const lastWeekValue = lastWeek?.[dataField] ?? 0;

  useEffect(() => {
    if (current) onValueChange?.(currentValue);
  }, [currentValue]);

  const percentChange =
    lastWeekValue === 0
      ? 100
      : ((currentValue - lastWeekValue) / lastWeekValue) * 100;

  const isPositive = percentChange >= 0;

  const chartValues = chartData.map((d) => Number(d.value));

  const chartConfig = {
    height: 60,
    autoFit: true,
    smooth: true,
    data: chartData.map((d) => Number(d.value)),
    // color: isPositive ? '#3f8600' : '#cf1322',
    color: '#4A90E2',
    lineStyle: {
      color: '#4A90E2',
      lineWidth: 2,
    },
    areaStyle: {
      fill: 'l(270) 0:#4A90E2 0.5:#87CEEB 1:#E6F3FF', // Linear gradient từ trên xuống dưới
      fillOpacity: 0.6,
    },
    // Thêm tooltip để hiển thị giá trị chi tiết
    tooltip: {
      customContent: (title: string, items: any[]) => {
        if (!items || items.length === 0) return '';

        const index = parseInt(title);

        const dataPoint = chartData[index];

        if (!dataPoint) return '';

        return `
          <div style="padding: 8px;">
            <div>Ngày: ${dataPoint.date}</div>
            <div>Giá trị: ${dataPoint.value.toLocaleString()}</div>
          </div>
        `;
      },
    },
  };

  const renderChart = () => {
    if (chartData.length === 0) {
      return (
        <div
          style={{
            height: 60,
            display: 'flex',
            alignItems: 'center',
            justifyContent: 'center',
            color: '#999',
            borderRadius: '4px',
          }}
        >
          Không có dữ liệu
        </div>
      );
    }

    switch (chartType) {
      case 'bar':
        return (
          <TinyColumn height={60} autoFit data={chartValues} color="#1890ff" />
        );
      case 'progress':
        const latestValue = chartValues[chartValues.length - 1] ?? 0;
        return (
          <Progress
            percent={latestValue}
            showInfo={false}
            strokeColor={{
              '0%': '#108ee9',
              '100%': '#87d068',
            }}
          />
        );
      case 'area':
      default:
        return <TinyArea {...chartConfig} />;
    }
  };

  return (
    <StatisticCard
      loading={isLoading}
      title={
        <>
          <span>{title}</span>
        </>
      }
      statistic={{
        title: icon,
        value: currentValue,
        formatter: (val) => <CountUp end={val} duration={1} separator="," />,
        description: (
          <Statistic
            title=""
            value={percentChange}
            formatter={() => (
              <span
                style={{
                  color: isPositive ? '#3f8600' : '#cf1322',
                  fontWeight: 500,
                  fontSize: 14,
                }}
              >
                So với tuần trước: {isPositive ? '+' : '-'}
                {Math.abs(percentChange).toFixed(1)}%
                {isPositive ? (
                  <TrendingUpIcon
                    fontSize="small"
                    style={{ verticalAlign: 'middle', marginLeft: 4 }}
                  />
                ) : (
                  <TrendingDownIcon
                    fontSize="small"
                    style={{ verticalAlign: 'middle', marginLeft: 4 }}
                  />
                )}
              </span>
            )}
          />
        ),
      }}
      chart={renderChart()}
      style={{ width: 280 }}
    />
  );
};
