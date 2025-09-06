import { Col, Row, RowProps } from 'antd';
import { PageHeader } from '../../components';

import { Helmet } from 'react-helmet-async';
import MentionList from '../../components/Statistics/DeepAnalyze/MostPopularMention';
import HeaderSearchFilter from '../../components/Statistics/MaterialComponent/HeaderSearchFilter';
import { useFilterContext } from '../../components/Statistics/MaterialComponent/StatisticFilterContext';
import SentimentChart from '../../components/Statistics/DeepAnalyze/SentimentChart';
import PostInteractionLineChartByDate from '../../components/Statistics/LineChart/PostInteraction';
import { WordCloudByTopic } from '../../components/Statistics/DeepAnalyze/WorldCloudByTopic';
import TrendingOverview from '../../components/Statistics/DeepAnalyze/TrendingOverview';
import './General.css';
import { OverviewStatsBoard } from '../../components/dashboard/marketing/SocialStatsCard/SocialStatsCard';

const ROW_PROPS: RowProps = {
  gutter: [
    { xs: 8, sm: 16, md: 24, lg: 32 },
    { xs: 8, sm: 16, md: 24, lg: 32 },
  ],
};

export const BiddingDashboardPage = () => {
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
    <div className="deep-analysis-screen">
      <div>
        <Helmet>
          <title>Phân tích chuyên sâu | Hệ thống thu thập dữ liệu</title>
        </Helmet>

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
          <HeaderSearchFilter onFilterChange={handleFilterChange} />
        </div>

        <PageHeader title="Phân tích chuyên sâu" breadcrumbs={[]} />
        <Row>
          <Col sm={24} xl={10}>
            <MentionList />
          </Col>
          {/* <Col sm={24} xl={8} style={{ marginLeft: 10 }}>
            <MentionList />
          </Col> */}
          <Col xs={24} style={{ marginLeft: 10 }} lg={13}>
            <OverviewStatsBoard />
          </Col>
        </Row>

        <Row style={{ marginTop: 10 }}>
          <Col span={24}>
            <PostInteractionLineChartByDate />
          </Col>
        </Row>

        <Row style={{ marginTop: 10 }}>
          <Col span={24}>
            <SentimentChart />
          </Col>
          {/* <Col sm={24} xl={9} style={{ marginLeft: 20 }}>
            <CommentSentimentPieChart />
          </Col> */}
        </Row>
        <Row style={{ marginTop: 10 }}>
          <Col span={24}>
            <TrendingOverview />
          </Col>
        </Row>

        <Row style={{ marginTop: 10 }}>
          <Col span={24}>
            <WordCloudByTopic />
          </Col>
        </Row>

        <Row {...ROW_PROPS}>
          <Col sm={24} md={24} xl={18}></Col>
          <Col xs={24} md={24} xl={6}>
            <Row {...ROW_PROPS}>
              <Col md={12} xl={24}></Col>
              <Col md={12} xl={24}></Col>
            </Row>
          </Col>
        </Row>
      </div>
    </div>
  );
};
