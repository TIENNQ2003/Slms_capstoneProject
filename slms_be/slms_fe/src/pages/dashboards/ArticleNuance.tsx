import { Col, Row } from 'antd';
import { PageHeader } from '../../components';
import { Helmet } from 'react-helmet-async';
import { useStylesContext } from '../../context';

import PostSentimentStackedAreaChart from '../../components/Statistics/StackAreaChart/PostSentiment';
import HeaderSearchFilter from '../../components/Statistics/MaterialComponent/HeaderSearchFilter';
import { useFilterContext } from '../../components/Statistics/MaterialComponent/StatisticFilterContext';
import PostSentimentTable from '../../components/Statistics/StackAreaChart/PostSentimentTable';
import CommentSentimentPieChart from '../../components/Statistics/PieChart/CommentSentimentPiechart';

export const ArticleNuance = () => {
  const stylesContext = useStylesContext();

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
    <div>
      <Helmet>
        <title>Sắc thái bài viết | Hệ thống thu thập dữ liệu</title>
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

      <PageHeader title="Sắc thái bài viết" breadcrumbs={[]} />

      <Row {...stylesContext?.rowProps}>
        <Col sm={24} lg={16}>
          <Row {...stylesContext?.rowProps}></Row>
        </Col>
        {/* <Col sm={24} lg={8}>
          <CustomerReviewsCard />
        </Col> */}
        <Col span={24}>
          <PostSentimentStackedAreaChart />
        </Col>

        <Col span={24}>
          <PostSentimentTable />
        </Col>
        <Col span={24}>
          <CommentSentimentPieChart />
        </Col>
      </Row>
    </div>
  );
};
