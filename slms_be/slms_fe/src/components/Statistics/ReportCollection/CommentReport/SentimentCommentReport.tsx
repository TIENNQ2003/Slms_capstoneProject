import { Col, Row } from 'antd';
import CommentSentimentPieChart from '../../PieChart/CommentSentimentPiechart';
import CommentSentimentSummary from '../../HorizontalChart/CommentSentiment/CommentSentimentSummary';

export default function SentimentCommentReport() {
  return (
    <div>
      <Row>
        <Col xs={24} lg={12}>
          <CommentSentimentSummary />
        </Col>
        <Col xs={24} lg={10} style={{ marginLeft: '10px' }}>
          <CommentSentimentPieChart />
        </Col>
      </Row>
    </div>
  );
}
