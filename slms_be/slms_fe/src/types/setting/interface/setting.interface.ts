export interface TopicViewModel {
  id: number;
  name: string;
  createdDate: string;
  lastCrawlDate: string;
  updatedDate: string;
  searchType: number;
  crawlDateFrom: string | null;
  objectIds: number[];
  objects: ObjectShortViewModel[];
  keywordsList: TopicKeywordResponseViewModel[];
  settingsList: TopicSettingViewModel[];
  status: number;
  isAutoCrawler: boolean;
}

export interface ObjectShortViewModel {
  id: number;
  name: string;
  objectPlatform: number;
}

export interface TopicKeywordResponseViewModel {
  id: number;
  keyword: string;
}

export interface TopicSettingViewModel {
  id: number;
  crawlTime: string; // ISO string, ví dụ: "2025-07-27T17:00:00"
}

export interface PaginatedTopicSettingResponse<T> {
  items: T[];
  totalCount: number;
  pageIndex: number;
  pageSize: number;
}
