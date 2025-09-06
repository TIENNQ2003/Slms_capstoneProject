import React from 'react';
import { Divider, Typography } from 'antd';

const { Title } = Typography;

interface ReportConfig {
  summary?: boolean;
  reachGraph?: boolean;
  reactedChartByDate: boolean;
  context: boolean;
  recentMentions: boolean;
  topProfiles: boolean;
  volumeGraph: boolean;
  nonSocialGraph: boolean;
  summaryNumbers: boolean;
  popularMentions: boolean;
  activeProfiles: boolean;
  activeSites: boolean;
  trendingHashtags: boolean;
}

interface ChartImageMap {
  [key: string]: string; // e.g., { reactedChart: 'data:image/png;base64,...', volumeChart: '...' }
}

interface PDFContentRendererProps {
  config: ReportConfig;
  chartImages: ChartImageMap;
}

const PDFContentRenderer: React.FC<PDFContentRendererProps> = ({
  config,
  chartImages,
}) => {
  return (
    <div style={{ padding: '24px', background: '#fff', color: '#000' }}>
      {config.summary && (
        <>
          <Title level={5}>Tổng hợp lượt đề cập</Title>
          {/* Nội dung khác nếu có */}
          {/* <Divider /> */}
        </>
      )}

      {config.reachGraph && (
        <>
          {/* <Title level={5}>Biểu đồ phạm vi tiếp cận</Title>
          {chartImages.reachChart && (
            <img
              src={chartImages.reachChart}
              style={{ width: '100%' }}
              alt="Reach Chart"
            />
          )}
          <Divider /> */}
        </>
      )}

      {config.reactedChartByDate && (
        <>
          <Title level={5}>Biểu đồ tương tác theo ngày</Title>
          {config.reactedChartByDate && chartImages.reactedChart && (
            <img
              src={chartImages.reactedChart}
              style={{ width: '100%' }}
              alt="Reacted Chart"
            />
          )}
          <Divider />
        </>
      )}

      {config.volumeGraph && (
        <>
          {/* <Title level={5}>Biểu đồ khối lượng đề cập</Title>
          {chartImages.volumeChart && (
            <img
              src={chartImages.volumeChart}
              style={{ width: '100%' }}
              alt="Volume Chart"
            />
          )}
          <Divider /> */}
        </>
      )}

      {/* Thêm các phần khác tương tự nếu cần */}
    </div>
  );
};

export default PDFContentRenderer;
