export interface NewsItem {
  id: number;
  title: string;
  description: string;
  image: string;
  source: string;
  publishedAt: string;
  sentimentType: 'Tích cực' | 'Tiêu cực' | 'Trung lập';
}
