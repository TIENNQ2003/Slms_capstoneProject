import { Col, Row } from 'antd';
import { useStylesContext } from '../../../context';
import HeaderSearchFilter from '../MaterialComponent/HeaderSearchFilter';
import PostPlatformSummary from '../PostPlatformSummary';
import PostByDateLineChart from '../LineChart/PostByDate';
import ReusableBarChart from '../ReusableChartComponent/ReusableBarChart';
import { TotalCountStatistic } from '../ReusableChartComponent/TotalCountStatistics';

import { useFilterContext } from '../MaterialComponent/StatisticFilterContext';
import ExportBtn from '../../exportBtn/ExportBtn';
import { useEffect, useRef, useState } from 'react';
import axiosInstance from '../../../configs/AxiosConfig';
import dayjs from 'dayjs';
import CommentSentimentSummary from '../HorizontalChart/CommentSentiment/CommentSentimentSummary';

export default function OverviewStatisticPage() {
  const stylesContext = useStylesContext();

  const chart1Ref = useRef(null);
  const chart2Ref = useRef(null);
  const chart3Ref = useRef(null);
  const chart4Ref = useRef(null);
  const chart5Ref = useRef(null);

  const { filter, setFilter } = useFilterContext();

  const [userName, setUserName] = useState('SLMS User');
  const [postCount, setPostCount] = useState(0);
  const [commentCount, setCommentCount] = useState(0);
  const [reactionCount, setReactionCount] = useState(0);

  useEffect(() => {
    const fetchProfile = async () => {
      try {
        const res = await axiosInstance.get('/auth/profile');
        setUserName(res.data.fullName || 'SLMS User');
      } catch (error) {
        console.error('Lỗi khi lấy tên người dùng:', error);
      }
    };
    fetchProfile();
  }, []);

  const handleFilterChange = (
    from: string | null,
    to: string | null,
    topicId: string | null,
    topicName?: string | null // ✅ thêm dấu ? để tương thích
  ) => {
    setFilter({
      fromDate: from,
      toDate: to,
      topicId: topicId,
      topicName: topicName ?? null, // ✅ fallback undefined thành null
    });
  };

  return (
    <div>
      {/* Thanh filter search */}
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
        <div className="header-search-filter">
          <div style={{ display: 'flex', alignItems: 'center' }}>
            <HeaderSearchFilter onFilterChange={handleFilterChange} />

            <div style={{ marginLeft: 'auto' }}>
              <ExportBtn
                chartRefs={[
                  chart1Ref,
                  chart2Ref,
                  chart3Ref,
                  chart4Ref,
                  chart5Ref,
                ].map((ref, i) => ({
                  ref,
                  placeholderAltText: `general-chart-${i + 1}`,
                }))}
                fromDate={
                  filter.fromDate ||
                  dayjs().subtract(6, 'day').format('YYYY-MM-DD')
                }
                toDate={filter.toDate || dayjs().format('YYYY-MM-DD')}
                nowDate={dayjs().format('YYYY-MM-DD')}
                userName={userName}
                topicName={filter.topicName || ''}
                isTopic={!!filter.topicId}
                postCount={postCount}
                commentCount={commentCount}
                reactionCount={reactionCount}
              />
            </div>
          </div>
        </div>
      </div>

      {/* Nội dung các Chart */}
      <Row {...stylesContext?.rowProps}>
        <Col xs={24} lg={24}>
          <Row {...stylesContext?.rowProps}>
            <Col xs={24} md={24}>
              <Row gutter={[16, 16]}>
                <Col span={6}>
                  <TotalCountStatistic
                    title="Tổng số bài viết"
                    apiPath="/Statistics/total-posts-comments-by-user"
                    dataField="totalPosts"
                    onValueChange={(val) => setPostCount(val)}
                    // icon={<BarChartOutlined />}
                  />
                </Col>
                <Col span={6}>
                  <TotalCountStatistic
                    title="Tổng số lượt bình luận"
                    apiPath="/Statistics/total-posts-comments-by-user"
                    dataField="totalComments"
                    onValueChange={(val) => setCommentCount(val)}
                    // icon={<MessageOutlined />}
                  />
                </Col>
                <Col span={6}>
                  <TotalCountStatistic
                    title="Tổng số lượt cảm xúc"
                    apiPath="/Statistics/total-posts-comments-by-user"
                    dataField="totalReactions"
                    onValueChange={(val) => setReactionCount(val)}
                    chartType="bar"
                    // icon={}
                  />
                </Col>
                <Col span={6}>
                  <TotalCountStatistic
                    title="Tổng số lượt phạm vi tiếp cận"
                    apiPath="/Statistics/total-posts-comments-by-user"
                    dataField="totalReach"
                    onValueChange={(val) => setReactionCount(val)}
                    // icon={}
                  />
                </Col>

                {/* Add more statistics as needed */}
              </Row>
            </Col>

            <Col xs={24} md={24}>
              <Row>
                <Col xs={24} lg={12}>
                  <div>
                    <div ref={chart4Ref} style={{ marginTop: 10 }}>
                      <CommentSentimentSummary />
                    </div>
                    <div
                      ref={chart2Ref}
                      style={{ marginTop: 10, width: '90% ' }}
                    >
                      <PostPlatformSummary />
                    </div>
                  </div>
                </Col>
                <Col xs={24} lg={12}>
                  <div
                    style={{
                      display: 'flex',
                      flexDirection: 'column',
                      gap: 16,
                    }}
                  >
                    {/* <div ref={chart2Ref}>
                      <PostPlatformSummary />
                    </div> */}
                    <div ref={chart3Ref}>
                      <ReusableBarChart
                        title="Số bài viết theo nền tảng"
                        apiUrl="/Statistics/post-platform"
                      />
                    </div>
                  </div>
                </Col>
              </Row>
            </Col>

            <Col span={24}>
              <div
                style={{ display: 'flex', flexDirection: 'column', gap: 16 }}
                ref={chart5Ref}
              >
                <PostByDateLineChart />
              </div>
            </Col>
          </Row>
        </Col>
      </Row>
    </div>
  );
}
