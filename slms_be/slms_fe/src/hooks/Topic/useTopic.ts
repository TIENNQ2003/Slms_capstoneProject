import { useQuery } from '@tanstack/react-query';
import { mapStatusFromAPI, mapStatusToProgress } from '../../helper/Topic';
import { Topic } from '../../types/topic/interface/topic.interface';
import { api } from '../../helper/Post';
import axiosInstance from '../../configs/AxiosConfig';
import { Dayjs } from 'dayjs';

export const useTopics = () => {
  return useQuery({
    queryKey: ['topics'],
    queryFn: async () => {
      const response = await api.getTopics(1, 50);
      return response.items;
    },
    select: (topics: Topic[]) => {
      return topics.map((topic) => {
        const apiStatus = mapStatusFromAPI(Number(topic.status));
        return {
          ...topic,
          status: apiStatus,
          progress: mapStatusToProgress(apiStatus),
          totalPosts: 0,
          crawledPosts: 0,
        };
      });
    },
  });
};

export interface TopicItem {
  id: string;
  name: string;
  lastCrawlDate: string;
}

export const useTopicsQuery = (from: Dayjs, to: Dayjs) => {
  return useQuery<TopicItem[]>({
    queryKey: ['topics', from.format('YYYY-MM-DD'), to.format('YYYY-MM-DD')],
    queryFn: async () => {
      const res = await axiosInstance.get(
        '/Topics/Listing?pageIndex=1&pageSize=20'
      );
      return res.data.items || [];
    },
  });
};
