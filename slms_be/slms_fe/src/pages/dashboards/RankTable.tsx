import { Col, Row } from 'antd';
import { PageHeader } from '../../components';
import './General.css';
import { Helmet } from 'react-helmet-async';
import { useStylesContext } from '../../context';
import TopPostsByReactionTable from '../../components/Statistics/HighlightListComponent/TopPostList';
import TopTopicsByInteractionTable from '../../components/Statistics/HighlightListComponent/TopTopicList';

export const MarketingDashboardPage = () => {
  const stylesContext = useStylesContext();

  return (
    <div className="deep-analysis-screen">
      <Helmet>
        <title>Bảng xếp hạng / Hệ thông thu thập tin tức</title>
      </Helmet>
      <PageHeader title="Bảng xếp hạng" breadcrumbs={[]} />
      <Row {...stylesContext?.rowProps}>
        <Col span={24}>
          <TopPostsByReactionTable />
        </Col>
        <Col span={24}>
          <TopTopicsByInteractionTable />
        </Col>
      </Row>
    </div>
  );
};
