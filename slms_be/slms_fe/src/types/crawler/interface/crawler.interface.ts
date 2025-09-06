import { Topic } from '../../topic/interface/topic.interface';
import { StatusCrawlingNumber } from '../enum/crawler.enum';

export interface CrawlerSettings {
  batchSize: number;
  delay: number;
  maxRetries: number;
  timeout: number;
  dateRange: [string, string];
  autoSchedule: boolean;
  scheduleTime: string;
  platforms: number[];
}

export interface CrawlerJob extends Topic {
  progress: number;
  totalPosts: number;
  crawledPosts: number;
  platformName: string;
  isCrawling: boolean;
}

export interface IReceiveNotification {
  statusCode: number;
  message: string;
  title: string;
  messageCode: string;
  userIds: string[];
  data: ITopicCrawlingNotification;
}
export interface IApiKeyStatusNotification {
  statusCode?: string | number;
  message: string;
  messageCode: string; // "ApiKeyStatusUpdate"
  requestId: string;
  status: "processing" | "completed" | "error";
  data: {
    ApiKeyId?: string;
    requestId?: string;
  };
}
export interface IMediaEffectNotification {
  statusCode?: string | number;
  message: string;
  messageCode: string; // ✅ "MediaEffectStatusUpdate" (không phải "ApiKeyStatusUpdate")
  requestId?: string; // ✅ Optional vì có thể không có ở root level
  status?: "processing" | "completed" | "error"; // ✅ Optional vì có thể derive từ statusCode
  data: {
    requestId: string; // ✅ Chính là postId value
    messageCode?: string; // ✅ Có thể cần thêm
    status?: string;
    statusCode?: string;
    message?: string;
    result?: any; // ✅ Kết quả phân tích
  };
}

export interface ITopicCrawlingNotification {
  id: string;
  name: string;
  isCrawling: boolean;
  lastCrawlDate: string;
  searchType: number;
  status: StatusCrawlingNumber;
}

export interface ITopicCrawlingViewmodel {
  id: string;
  name: string;
  isCrawling: boolean;
  lastCrawlDate: string;
  searchType: number;
}
