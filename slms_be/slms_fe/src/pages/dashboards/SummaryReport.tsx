import { Col, Row } from 'antd';
import { PageHeader } from '../../components';
import { Helmet } from 'react-helmet-async';
import HeaderSearchFilter from '../../components/Statistics/MaterialComponent/HeaderSearchFilter';
import StatisticTabs from '../../components/Statistics/MaterialComponent/StatisticsTab';
import PostInteractionSummary from '../../components/Statistics/HorizontalChart/InteractivePostSummary';
import PostInteractionLineChartByDate from '../../components/Statistics/LineChart/PostInteraction';
import TopObjectsByPostsTable from '../../components/Statistics/HighlightListComponent/TopObjectList';
import TopPostsByReactionTable from '../../components/Statistics/HighlightListComponent/TopPostList';
import TopTopicsByInteractionTable from '../../components/Statistics/HighlightListComponent/TopTopicList';
import SectionTitleWithNumber from '../../components/Statistics/MaterialComponent/SectionTitleWithNumber';
import { useFilterContext } from '../../components/Statistics/MaterialComponent/StatisticFilterContext';
import PostSentimentStackedAreaChart from '../../components/Statistics/StackAreaChart/PostSentiment';
import TopPostsByReactionList from '../../components/Statistics/HighlightListComponent/TopPostByReactionList';
import './General.css';

export const ProjectsDashboardPage = () => {
  const { filter, setFilter } = useFilterContext();

  const handleFilterChange = (
    from: string | null,
    to: string | null,
    topicId: string | null,
    topicName?: string | null
  ) => {
    setFilter({
      fromDate: from,
      toDate: to,
      topicId: topicId,
      topicName: topicName || null,
    });
  };

  return (
    <div
      className="dashboard-container"
      style={{ padding: '0 24px', maxWidth: 1600, margin: '0 auto' }}
    >
      <Helmet>
        <title>Báo cáo tổng hợp | Hệ thống thu thập dữ liệu</title>
      </Helmet>

      {/* Sticky Header with Filter */}
      <div
        style={{
          position: 'sticky',
          top: 0,
          zIndex: 1000,
          background: 'white',
          padding: '20px',
          borderRadius: '16px',
          boxShadow: '0 2px 8px rgba(0,0,0,0.05)',
          marginBottom: '16px',
        }}
      >
        <div style={{ maxWidth: 1600, margin: '0 auto' }}>
          <HeaderSearchFilter onFilterChange={handleFilterChange} />
        </div>
      </div>

      {/* Main Content */}
      <div style={{ maxWidth: 1600, margin: '0 auto' }}>
        <PageHeader breadcrumbs={[]} title="Báo cáo tổng hợp" />

        <div style={{ marginBottom: 0 }}>
          <StatisticTabs />
        </div>

        {/* Section 1: Highlight Posts */}
        <div style={{ marginBottom: 48 }}>
          <SectionTitleWithNumber
            number={1}
            text="Tin bài đề cập nổi bật"
            style={{ marginBottom: 24 }}
          />
          <Row gutter={[24, 24]}>
            <Col xs={24} xl={24}>
              <TopPostsByReactionList />
            </Col>
          </Row>
        </div>

        {/* Section 3: Interaction Metrics */}
        <div style={{ marginBottom: 48, flexDirection: 'row' }}>
          <Row gutter={[24, 24]} style={{ marginBottom: 24 }}>
            <Col span={24}>
              <PostInteractionSummary />
            </Col>
          </Row>
          <Row gutter={[24, 24]}>
            <Col span={24}>
              <PostInteractionLineChartByDate />
            </Col>
          </Row>
        </div>

        {/* Section 4: Sentiment Trends */}
        <div style={{ marginBottom: 48 }}>
          <SectionTitleWithNumber
            number={4}
            text="Diễn biến sắc thái bài viết"
            style={{ marginBottom: 24 }}
          />
          <Row gutter={[24, 24]}>
            <Col span={24}>
              <PostSentimentStackedAreaChart />
            </Col>
          </Row>
        </div>

        {/* Section 5: Top Rankings */}
        <div style={{ marginBottom: 48 }}>
          <Row gutter={[24, 24]} style={{ marginBottom: 24 }}>
            <Col span={24}>
              <TopObjectsByPostsTable />
            </Col>
          </Row>
          <Row gutter={[24, 24]}>
            <>
              <SectionTitleWithNumber number={6} text="Chuyên đề nổi bật" />
              <Col span={24}>
                <TopTopicsByInteractionTable />
              </Col>
            </>
          </Row>
        </div>
      </div>
    </div>
  );
};
