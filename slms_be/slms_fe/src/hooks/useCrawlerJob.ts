// hooks/useCrawlerJobs.ts
import { useQuery } from '@tanstack/react-query';
import { CrawlerJob } from '../types/crawler/interface/crawler.interface';
import { api } from '../pages/crawler/GetListPostByTopic';

export const useCrawlerJobs = () => {
  return useQuery<CrawlerJob[]>({
    queryKey: ['crawler-jobs'],
    queryFn: () => api.getTopics(), // giả sử đây là API bạn dùng để lấy danh sách jobs
    staleTime: 1000 * 60 * 5, // cache trong 5 phút
    refetchOnWindowFocus: false,
  });
};
