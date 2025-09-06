import { Card, Col, Row } from 'antd';
import { TotalCountStatistic } from '../../../Statistics/ReusableChartComponent/TotalCountStatistics';
import StatTitleWithHelp from './StatTitleWithHelp';

const helpMap: Record<string, string> = {
  totalPosts: 'Tổng số bài viết/đề cập trong khoảng thời gian được chọn.',
  totalReach: 'Tổng số người có thể đã tiếp cận các bài viết/đề cập.',
  positiveMentions: 'Số lượng đề cập mang sắc thái tích cực.',
  negativeMentions: 'Số lượng đề cập mang sắc thái tiêu cực.',
  averagePresenceScore:
    'Trung bình mỗi bài viết có bao nhiêu lượt tiếp cận (Tổng lượt tiếp cận/Tổng số bài viết).',

  nonSocialReach:
    'Tổng phạm vi tiếp cận từ các kênh phi mạng xã hội (báo chí, blog, diễn đàn…).',
  userGeneratedContent:
    'Số lượng người dùng cá nhân tạo nội dung về chủ đề này.',
};

export const OverviewStatsBoard = () => {
  return (
    <Card style={{ maxHeight: 500, overflowY: 'auto' }}>
      <Row gutter={[16, 16]} style={{ display: 'flex', flexWrap: 'wrap' }}>
        {(
          [
            { title: 'Tổng lượt đề cập', field: 'totalPosts' },
            { title: 'Tổng phạm vi tiếp cận', field: 'totalReach' },
            { title: 'Đề cập tích cực', field: 'positiveMentions' },
            { title: 'Đề cập tiêu cực', field: 'negativeMentions' },
            {
              title: 'Điểm hiện diện trung bình',
              field: 'averagePresenceScore',
            },
            { title: 'Phạm vi tiếp cận phi xã hội', field: 'nonSocialReach' },
            {
              title: 'Số lượng người tạo nội dung',
              field: 'userGeneratedContent',
            },
          ] as Array<{
            title: string;
            field: keyof import('../../../Statistics/ReusableChartComponent/TotalCountStatistics').TotalStatsResponse;
          }>
        ).map(({ title, field }) => (
          <Col
            key={field}
            xs={24}
            sm={12}
            md={8}
            lg={8}
            xl={8}
            style={{ minWidth: 293 }}
          >
            <TotalCountStatistic
              title={
                <StatTitleWithHelp label={title} helpText={helpMap[field]} />
              }
              dataField={field}
              chartType="area"
            />
          </Col>
        ))}
      </Row>
    </Card>
  );
};
