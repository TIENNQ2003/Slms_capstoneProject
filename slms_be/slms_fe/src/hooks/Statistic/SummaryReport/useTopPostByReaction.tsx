import { useQuery } from '@tanstack/react-query';
import { PostData } from '../../../types/post/interface/post.interface';
import axiosInstance from '../../../configs/AxiosConfig';

export const useTopPostsByReaction = (filter: Record<string, any>) => {
  return useQuery<PostData[]>({
    queryKey: ['top-posts-by-reaction', filter],
    queryFn: async () => {
      const res = await axiosInstance.get('/Statistics/top-posts-by-reaction', {
        params: filter,
      });
      return res.data.data;
    },
    staleTime: 1000 * 60 * 5,
  });
};
