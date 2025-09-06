import dayjs from 'dayjs';
import { CrawlerSettings } from '../types/crawler/interface/crawler.interface';
import { IGetListPostByTopicId } from '../types/post/interface/post.interface';

export const DEFAULT_SETTINGS: CrawlerSettings = {
  batchSize: 100,
  delay: 1000,
  maxRetries: 3,
  timeout: 30000,
  dateRange: [
    dayjs().subtract(7, 'days').startOf('day').toISOString(),
    dayjs().endOf('day').toISOString(),
  ],
  autoSchedule: false,
  scheduleTime: '09:00',
  platforms: [1],
};

export function buildQueryParams(params: IGetListPostByTopicId): string {
  const query = new URLSearchParams();

  Object.entries(params).forEach(([key, value]) => {
    if (value !== undefined && value !== null && value !== '') {
      query.append(key, value.toString());
    }
  });

  return query.toString();
}
