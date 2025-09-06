import React, { useState } from 'react';
import {
  Row,
  Col,
  Typography,
  Switch,
  Button,
  Divider,
  message,
  notification,
} from 'antd';
import { CheckCircleFilled } from '@ant-design/icons';
import excelIllustration from '../../../assets/10191042.jpg';
import './ExportPDFReport.css';
import HeaderSearchFilter from '../../../components/Statistics/MaterialComponent/HeaderSearchFilter';
import {
  FilterProvider,
  useFilterContext,
} from '../../../components/Statistics/MaterialComponent/StatisticFilterContext';
import axiosInstance from '../../../configs/AxiosConfig';

const { Title, Paragraph, Text } = Typography;

const defaultConfig = {
  sentimentPost: true,
  numericalSummary: true,
  context: true,
  reactedChartByDate: true,
  topPostMentions: true,
  topUrlActive: true,
  activeSites: false,
  trendingHashtags: true,
};

const configLabels: Record<keyof typeof defaultConfig, string> = {
  sentimentPost: 'Diễn biến cảm xúc bài viết',
  numericalSummary: 'Tóm tắt số',
  context: 'Bối cảnh thảo luận',
  reactedChartByDate: 'Biểu đồ tương tác theo ngày',
  topPostMentions: 'Bài đăng đề cập phổ biến nhất',
  topUrlActive: 'Đường dẫn nổi bật',
  activeSites: 'Trang web hoạt động nhiều nhất',
  trendingHashtags: 'Hashtag thịnh hành',
};

// Map frontend keys to backend keys
const chartKeyMap: Record<string, string> = {
  reactedChartByDate: 'PostByDate',
  sentimentPost: 'CommentSentiment',
  numericalSummary: 'TotalPostComment',
  context: 'WordCloud',
  topPostMentions: 'TopPostMentions',
  topUrlActive: 'MostActiveUrl',
  activeSites: 'MostActiveWebUrl',
  trendingHashtags: 'PopularHasTag',
};

const PdfReportConfiguratorContent: React.FC = () => {
  const [config, setConfig] = useState(defaultConfig);
  const { filter, setFilter } = useFilterContext();

  const [loading, setLoading] = useState(false);

  const handleToggle = (key: keyof typeof config) => {
    setConfig((prev) => ({ ...prev, [key]: !prev[key] }));
  };

  const handleFilterChange = (
    from: string | null,
    to: string | null,
    topicId: string | null,
    topicName?: string | null
  ) => {
    setFilter({
      fromDate: from,
      toDate: to,
      topicId,
      topicName: topicName || null,
    });
  };

  const handleGenerate = async () => {
    try {
      setLoading(true);

      const enabledCharts = Object.entries(config)
        .filter(([_, value]) => value)
        .map(([key]) => chartKeyMap[key]);

      const payload = {
        topicId: filter.topicId,
        fromDate: filter.fromDate,
        toDate: filter.toDate,
        enabledCharts,
      };

      const response = await axiosInstance.post(
        '/ExportToPdfs/export-pdf',
        JSON.stringify(payload),
        {
          responseType: 'blob',
          headers: {
            'Content-Type': 'application/json',
          },
        }
      );

      const blob = await response.data;

      const downloadUrl = window.URL.createObjectURL(blob);

      const a = document.createElement('a');

      a.href = downloadUrl;

      const disposition = response.headers['content-disposition'];
      const match = disposition?.match(/filename\*=UTF-8''(.+)/);
      const filename = match
        ? decodeURIComponent(match[1])
        : 'SLMS_Báo_cáo_thu_thập.pdf';

      a.download = filename;
      document.body.appendChild(a);
      a.click();
      a.remove();
      window.URL.revokeObjectURL(downloadUrl);

      notification.success({
        message: 'Xuất báo cáo bằng file PDF',
        description: 'Hệ thống đang xử lý xuất file PDF thành công!',
      });
    } catch (err) {
      console.error(err);
      message.error({ content: 'Xuất báo cáo thất bại', key: 'pdf' });
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="pdf-configurator">
      <div className="sticky-header">
        <HeaderSearchFilter onFilterChange={handleFilterChange} />
      </div>
      <Row gutter={32}>
        <Col xs={24} md={16}>
          <Title level={4}>Lựa chọn nội dung báo cáo</Title>
          <Row gutter={[16, 12]}>
            {Object.entries(defaultConfig).map(([key]) => (
              <Col span={12} key={key}>
                <div className="option-item">
                  <Text>{configLabels[key as keyof typeof config]}</Text>
                  <Switch
                    checked={config[key as keyof typeof config]}
                    onChange={() => handleToggle(key as keyof typeof config)}
                  />
                </div>
              </Col>
            ))}
          </Row>
          <Divider />
          <Button
            className="generate-button"
            type="primary"
            block
            onClick={handleGenerate}
            loading={loading}
          >
            Xuất báo cáo
          </Button>
        </Col>
        <Col xs={24} md={8}>
          <img src={excelIllustration} alt="report" className="about-image" />
          <Paragraph className="about-paragraph">
            Xuất báo cáo PDF dễ dàng với các biểu đồ trực quan và thiết kế đẹp
            mắt.
          </Paragraph>
          <ul className="about-list">
            <li>
              <CheckCircleFilled className="about-icon" /> Báo cáo các chỉ số
              tương tác
            </li>
            <li>
              <CheckCircleFilled className="about-icon" /> Tùy chọn nội dung cần
              xuất
            </li>
            <li>
              <CheckCircleFilled className="about-icon" /> Xuất file PDF dễ dàng
            </li>
            <li>
              <CheckCircleFilled className="about-icon" /> Thiết kế chuyên
              nghiệp
            </li>
          </ul>
        </Col>
      </Row>
    </div>
  );
};

const PdfReportConfigurator: React.FC = () => (
  <FilterProvider>
    <PdfReportConfiguratorContent />
  </FilterProvider>
);

export default PdfReportConfigurator;
