import { useQuery } from '@tanstack/react-query';
import { useMemo } from 'react';
import { FilterBaseState } from '../../types/post/interface/post.interface';
import axiosInstance from '../../configs/AxiosConfig';

const buildQueryParamsWithArrays = (params: FilterBaseState) => {
  const searchParams = new URLSearchParams();
  Object.entries(params).forEach(([key, value]) => {
    if (Array.isArray(value)) {
      value.forEach((v) => searchParams.append(key, v.toString()));
    } else if (value !== undefined && value !== null) {
      searchParams.append(key, value.toString());
    }
  });
  return searchParams.toString();
};

export const usePostsByTopic = (
  params: FilterBaseState,
  enabled: boolean = true
) => {
  // Tạo queryKey ổn định bằng cách sử dụng useMemo
  const queryKey = useMemo(() => {
    // Tạo object đã được sort để đảm bảo consistency
    const sortedParams = Object.keys(params)
      .sort()
      .reduce(
        (acc, key) => {
          const value = params[key as keyof FilterBaseState];
          if (Array.isArray(value)) {
            acc[key] = [...value].sort();
          } else {
            acc[key] = value;
          }
          return acc;
        },
        {} as Record<string, any>
      );

    return ['posts-by-topic', sortedParams];
  }, [params]);

  const queryString = useMemo(
    () => buildQueryParamsWithArrays(params),
    [params]
  );

  return useQuery({
    queryKey,
    queryFn: async () => {
      const res = await axiosInstance.get(`/Posts/Listing?${queryString}`);
      return res.data;
    },
    enabled,

    refetchOnWindowFocus: false, // Tắt refetch khi focus window
    refetchOnMount: false, // Tắt refetch khi mount lại
  });
};
