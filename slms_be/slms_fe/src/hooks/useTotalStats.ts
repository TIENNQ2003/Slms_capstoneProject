import { useQueries } from '@tanstack/react-query';
import dayjs from 'dayjs';
import axiosInstance from '../configs/AxiosConfig';
import { generateDateRange } from '../helper/Statistic';
import {
  DailyStatData,
  TotalStatsResponse,
} from '../types/statistic/interface/statistic.interface';
import React from 'react';

export const useTotalStats = (
  filter: Record<string, any>,
  dataField: keyof TotalStatsResponse
) => {
  const makeParams = (from: string, to: string) => {
    const params: Record<string, string> = {};

    Object.entries(filter).forEach(([key, val]) => {
      if (
        val !== null &&
        val !== undefined &&
        key !== 'fromDate' &&
        key !== 'toDate'
      ) {
        params[key] = String(val);
      }
    });

    // Ưu tiên from/to ở tham số truyền vào
    params['FromDate'] = from;
    params['ToDate'] = to;

    return params;
  };

  const today = filter.toDate ?? dayjs().format('YYYY-MM-DD');

  const sevenDaysAgo =
    filter.fromDate ?? dayjs().subtract(7, 'day').format('YYYY-MM-DD');

  const prevSevenDaysAgo = dayjs(sevenDaysAgo)
    .subtract(7, 'day')
    .format('YYYY-MM-DD');

  const prevToday = dayjs(today).subtract(7, 'day').format('YYYY-MM-DD');

  const queries = useQueries({
    queries: [
      {
        queryKey: ['stats', makeParams(sevenDaysAgo, today)],
        queryFn: () =>
          axiosInstance
            .get('/Statistics/total-posts-comments-by-user', {
              params: makeParams(sevenDaysAgo, today),
            })
            .then((res) => res.data.data),
      },
      {
        queryKey: ['stats', makeParams(prevSevenDaysAgo, prevToday)],
        queryFn: () =>
          axiosInstance
            .get('/Statistics/total-posts-comments-by-user', {
              params: makeParams(prevSevenDaysAgo, prevToday),
            })
            .then((res) => res.data.data),
      },
    ],
  });

  const current = queries[0].data as TotalStatsResponse;

  const lastWeek = queries[1].data as TotalStatsResponse;

  const chartData = React.useMemo(() => {
    if (!current?.dailyStats) {
      // Fallback: nếu không có dailyStats, tạo dữ liệu đồng đều
      const dateRange = generateDateRange(sevenDaysAgo, today);

      const currentValue = current?.[dataField] ?? 0;

      return dateRange.map((date) => ({
        date,
        value: Math.round(currentValue / dateRange.length),
      }));
    }

    // Sử dụng dữ liệu thực từ dailyStats
    return current.dailyStats.map((stat) => ({
      date: stat.date,
      value: stat[dataField as keyof DailyStatData] ?? 0,
    }));
  }, [current, dataField, sevenDaysAgo, today]);

  return {
    current,
    lastWeek,
    isLoading: queries.some((q) => q.isLoading),
    isError: queries.some((q) => q.isError),
    chartData: chartData,
  };
};
