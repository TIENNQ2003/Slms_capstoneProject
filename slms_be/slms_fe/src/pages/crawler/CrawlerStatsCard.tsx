import { Row, Col, Statistic, Card } from 'antd';
import { StatusCrawling } from '../../types/crawler/enum/crawler.enum';
import { CrawlerJob } from '../../types/crawler/interface/crawler.interface';
import './CrawlerStatsCard.css';

interface Props {
  jobs: CrawlerJob[];
}

const CrawlerStatsCards = ({ jobs }: Props) => {
  const running = jobs.filter(
    (j) => j.status === StatusCrawling.Running
  ).length;
  const completed = jobs.filter(
    (j) => j.status === StatusCrawling.Completed
  ).length;
  const pending = jobs.filter(
    (j) => j.status === StatusCrawling.Pending
  ).length;

  return (
    <Card
      title="Tiến độ thu thập"
      bordered={false}
      className="mb-6 shadow-sm"
      style={{ marginTop: '16px', marginBottom: '16px' }}
    >
      <Row gutter={[16, 16]}>
        <Col xs={6} sm={6} md={6} lg={6}>
          <div className="text-center">
            <Statistic
              title="Đang chạy"
              value={running}
              valueStyle={{ color: '#1890ff' }}
            />
          </div>
        </Col>
        <Col xs={6} sm={6} md={6} lg={6}>
          <div className="text-center">
            <Statistic
              title="Đã hoàn thành"
              value={completed}
              valueStyle={{ color: '#52c41a' }}
            />
          </div>
        </Col>
        <Col xs={6} sm={6} md={6} lg={6}>
          <div className="text-center">
            <Statistic
              title="Chờ thực hiện"
              value={pending}
              valueStyle={{ color: '#fa8c16' }}
            />
          </div>
        </Col>
        <Col xs={6} sm={6} md={6} lg={6}>
          <div className="text-center">
            <Statistic
              title="Tổng chuyên đề"
              value={jobs.length}
              valueStyle={{ color: '#722ed1' }}
            />
          </div>
        </Col>
      </Row>
    </Card>
  );
};

export default CrawlerStatsCards;
