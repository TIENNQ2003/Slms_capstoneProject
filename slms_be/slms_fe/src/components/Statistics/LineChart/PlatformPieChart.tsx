import { ReusablePieChart } from '../ReusableChartComponent/ReusablePieChart';

interface PlatformData {
  platform: string;
  totalPosts: number;
}

export default function PlatformPieChart() {
  return (
    <ReusablePieChart<PlatformData>
      apiUrl="/Statistics/post-platform"
      title="Tỉ lệ bài viết theo nguồn"
      dataMapper={(data) =>
        data.map((item) => ({
          label: item.platform,
          value: item.totalPosts,
        }))
      }
    />
  );
}
