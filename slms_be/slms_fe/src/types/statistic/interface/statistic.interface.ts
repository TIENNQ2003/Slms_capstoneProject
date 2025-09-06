import { ReactNode } from 'react';

export interface ReusableLineChartProps<T> {
  apiUrl: string;
  title: string;
  dataMapper: (data: T[] | null | undefined) => {
    xAxis: string[];
    series: {
      data: number[];
      label: string;
      color?: string;
    }[];
  };
  selectedPlatform: string;
  onPlatformChange: (value: string) => void;
}
export interface PostByDateData {
  date: string;
  totalPosts: number;
  platforms?: [
    {
      platform: string;
      postCount: number;
    },
  ];
}

export interface PlatformData {
  platform: string;
  totalPosts: number;
}

export interface PieChartItem {
  label: string;
  value: number;
}

export interface ReusablePieChartProps<T> {
  apiUrl: string;
  title: string;
  dataMapper: (apiData: T[]) => PieChartItem[];
}

export interface BarChartDataItem {
  platform: string;
  totalPosts: number;
}

export interface StatisticFilter {
  fromDate: string | null;
  toDate: string | null;
  topicId: string | null;
  topicName: string | null;
}

export interface ReusableBarChartProps {
  title: string;
  apiUrl: string; // Ví dụ: "/Statistics/posts-by-platform" // Optional: Nếu cần truyền params filter date
}

export interface StatisticTabsProps {
  overviewContent: ReactNode;
  // socialContent: ReactNode;
  // websiteContent: ReactNode;
}

export interface StatisticCardProps {
  title: string;
  apiPath: string;
  dataField: string;
  icon?: React.ReactNode;
}

export interface AIInsightModalProps<T> {
  visible: boolean;
  onClose: () => void;
  dataForAI: T[];
  ChartComponent: React.ReactNode;
}

export interface ProgressSummaryCardProps<T> {
  title: string;
  apiUrl: string;
  dataMapper: (
    data: T[]
  ) => { label: string; totalPostCount: number; color?: string }[];
}

export interface TopicData {
  topicName: string;
  totalPostCount: number;
}

export interface SentimentData {
  commentSentimentType: string;
  totalComments: number;
}

export interface InteractionData {
  date: string;
  totalReactions: number;
  totalComments: number;
  totalReshares: number;
}

export interface TotalStatsResponse {
  totalPosts: number;
  totalComments: number;
  totalReach: number;
  totalReactions: number;
  positiveMentions: number;
  negativeMentions: number;
  socialMentions: number;
  nonSocialMentions: number;
  socialReach: number;
  nonSocialReach: number;
  userGeneratedContent: number;
  ave: number;
  averagePresenceScore: number;
  dailyStats?: DailyStatData[];
}

export interface DailyStatData {
  date: string;
  totalPosts: number;
  totalComments: number;
  totalReach: number;
  totalReactions: number;
  positiveMentions: number;
  negativeMentions: number;
  socialMentions: number;
  nonSocialMentions: number;
  userGeneratedContent: number;
  ave: number;
  averagePresenceScore: number;
}
