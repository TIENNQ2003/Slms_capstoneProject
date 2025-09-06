export interface Post {
  originPostId: string;
  postId: string;
  id: string;
  title: string;
  content: string;
  author: string;
  postPlatform: number;
  sentiment: number;
  publishDate: string;
  createdDate: string;
  originUrl: string;
  url: string;
  authorImageUrl: string;
  object: {
    name: string;
    objectPlatform: string;
    type: string;
    url: string;
  };
}

export interface IGetListPostByTopicId {
  pageIndex: number;
  pageSize: number;
  searchTitle?: string;
  TopicIds?: string;
  objectId?: string;
  sentiment?: number;
  Platform?: number;
  fromDate?: string;
  toDate?: string;
  sortField?: string;
  sortOrder?: string;
}

export interface PostData {
  title: string;
  objectName: string;
  postPlatform: string;
  objectType: string;
  reactionCount: number;
  publishDate?: string;
  commentCount?: number;
  originUrl?: string;
}

export interface FilterState {
  Platforms?: number[];
  Sentiments?: number[];
  MediaEffects?: number[];
  SearchTitle?: string;
}

export interface FilterBaseState {
  Platforms?: number[];
  Sentiments?: number[];
  MediaEffects?: number[];
  SearchTitle?: string;
  pageIndex?: number;
  pageSize?: number;
  TopicIds: string;
  fromDate?: string;
  toDate?: string;
  SortOrder?: string;
}

export interface PaginationState {
  current: number;
  pageSize: number;
  total: number;
}
