import axiosInstance from '../configs/AxiosConfig';
import { FilterBaseState } from '../types/post/interface/post.interface';

export const extractUsername = (url: string): string => {
  const match = url.match(/tiktok\.com\/@([^/]+)/);
  return match ? `${match[1]}` : '@unknown';
};

// Helper: Fake avatar tạm thời
export const getRandomAvatar = () => {
  const avatars = [
    'https://images.unsplash.com/photo-1494790108755-2616b332446c?w=50&h=50&fit=crop',
    'https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?w=50&h=50&fit=crop',
    'https://images.unsplash.com/photo-1544005313-94ddf0286df2?w=50&h=50&fit=crop',
  ];
  return avatars[Math.floor(Math.random() * avatars.length)];
};

export const api = {
  async getTopics(pageIndex = 1, pageSize = 5) {
    const response = await axiosInstance.get(
      `/Topics/Listing?pageIndex=${pageIndex}&pageSize=${pageSize}`
    );
    return response.data;
  },

  async getTopicById(topicId: string) {
    const response = await axiosInstance.get(`/Topics/${topicId}`);
    return response.data;
  },

  async crawlDataByTopicId(topicId: string) {
    const response = await axiosInstance.post(
      `/CrawlerDatas/CrawlDataByTopicById/${topicId}`
    );

    return response.data;
  },

  async deleteTopicById(topicId: string) {
    await axiosInstance.delete(`/Topics/DeleteTopic/${topicId}`);
  },

  async getPostsByTopic(params: FilterBaseState) {
    const queryString = buildQueryParamsWithArrays(params);

    const url = `/Posts/Listing?${queryString}`;

    const response = await axiosInstance.get(url);
    return response.data;
  },
};

const buildQueryParamsWithArrays = (params: FilterBaseState) => {
  const searchParams = new URLSearchParams();

  Object.entries(params).forEach(([key, value]) => {
    if (Array.isArray(value)) {
      // Add multiple values for the same key
      value.forEach((v) => searchParams.append(key, v.toString()));
    } else if (value !== undefined && value !== null) {
      searchParams.append(key, value.toString());
    }
  });

  return searchParams.toString();
};

export const getEmbedUrlHomepage = async (
  originUrlTiktok: string
): Promise<string> => {
  try {
    let finalUrl = originUrlTiktok;

    // Nếu là link rút gọn vt.tiktok.com thì gọi API backend để resolve
    if (originUrlTiktok.includes('vt.tiktok.com')) {
      const res = await fetch(
        `/api/Tiktok/resolve-url?shortUrl=${encodeURIComponent(
          originUrlTiktok
        )}`
      );
      if (res.ok) {
        const data = await res.json();
        finalUrl = data.resolvedUrl || originUrlTiktok;
      }
    }

    // Lấy videoId từ link gốc
    const match = finalUrl.match(/video\/(\d+)/);
    if (match && match[1]) {
      return `https://www.tiktok.com/embed/${match[1]}`;
    }

    return '';
  } catch (e) {
    console.error('getEmbedUrl error:', e);
    return '';
  }
};

export const getEmbedUrl = (url: string): string | null => {
  try {
    const parsed = new URL(url);
    const hostname = parsed.hostname;
    const pathname = parsed.pathname;

    if (hostname.includes('youtube.com') || hostname.includes('youtu.be')) {
      const videoId =
        parsed.searchParams.get('v') || parsed.pathname.split('/').pop();
      return `https://www.youtube.com/embed/${videoId}`;
    }

    if (hostname.includes('tiktok.com')) {
      const id = pathname.split('/').filter(Boolean).pop();
      return `https://www.tiktok.com/embed/${id}`;
    }

    if (hostname.includes('facebook.com')) {
      // Trường hợp video rõ ràng
      if (pathname.includes('/videos/')) {
        return `https://www.facebook.com/plugins/video.php?href=${encodeURIComponent(
          url
        )}&show_text=false&autoplay=1`;
      }

      // Trường hợp bài post Facebook bất kỳ (bài viết, reels, ảnh, v.v)
      if (
        pathname.includes('/posts/') ||
        pathname.includes('/permalink.php') ||
        pathname.match(/\/\d{15,}$/) // postId cuối URL
      ) {
        return `https://www.facebook.com/plugins/post.php?href=${encodeURIComponent(
          url
        )}&show_text=true`;
      }

      // Có thể mở rộng thêm cho reels sau này
    }

    // Các báo sẽ bị từ chối iframe
    if (
      hostname.includes('vnexpress.net') ||
      hostname.includes('tuoitre.vn') ||
      hostname.includes('thanhnien.vn') ||
      hostname.includes('nhandan.vn')
      // hostname.includes('facebook.com')
    ) {
      return null;
    }

    return null;
  } catch {
    return null;
  }
};
