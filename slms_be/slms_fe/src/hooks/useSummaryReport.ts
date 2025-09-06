import { useQueries } from '@tanstack/react-query';
import axiosInstance from '../configs/AxiosConfig';

export const useSummaryReportData = (filter: Record<string, any>) => {
  const queries = useQueries({
    queries: [
      {
        queryKey: ['summary-stats', filter],
        queryFn: () =>
          axiosInstance
            .get('/Statistics/total-posts-comments-by-user', {
              params: filter,
            })
            .then((res) => res.data.data),
      },
      {
        queryKey: ['top-posts', filter],
        queryFn: () =>
          axiosInstance
            .get('/Statistics/top-posts-by-reaction', { params: filter })
            .then((res) => res.data.data),
      },
      {
        queryKey: ['post-platform', filter],
        queryFn: () =>
          axiosInstance
            .get('/Statistics/post-platform-summary', { params: filter })
            .then((res) => res.data.data),
      },
    ],
  });

  return {
    summaryStats: queries[0],
    topPosts: queries[1],
    postPlatform: queries[2],
    isLoading: queries.some((q) => q.isLoading),
    isError: queries.some((q) => q.isError),
  };
};
