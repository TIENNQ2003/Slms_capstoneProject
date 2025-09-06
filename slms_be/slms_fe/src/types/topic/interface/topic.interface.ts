import { StatusCrawling } from '../../crawler/enum/crawler.enum';

export interface Topic {
  id: string;
  name: string;
  userId: string;
  createdDate: string;
  updatedDate: string | null;
  lastCrawlDate: string;
  searchType: number;
  objectIds: string[];
  keywordsList: Array<{
    id: string;
    keyword: string;
  }>;
  settingsList: Array<{
    id: string;
    crawlTime: string;
    lastCrawlTime: string;
  }>;
  crawlDateFrom: string;
  status: StatusCrawling;
}

export interface TopicData {
  topicName: string;
  reactionCount: number;
  commentCount: number;
  reshareCount: number;
  totalInteraction: number;
}
