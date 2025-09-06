import React, { useEffect, useRef, useState, useCallback } from 'react';
import ReactMarkdown from 'react-markdown';
import {
  Avatar,
  Tag,
  Pagination,
  Spin,
  Empty,
  Button,
  Drawer,
  Typography,
  Space,
  message,
  Select,
} from 'antd';
import {
  LikeOutlined,
  MessageOutlined,
  BarChartOutlined,
  LoadingOutlined,
} from '@ant-design/icons';
import { motion } from 'framer-motion';
import axiosInstance from '../../configs/AxiosConfig';
import { usePostByMediaEffect } from '../../hooks/Post/usePostMediaEffect';

interface Comment {
  id: string;
  postId: string;
  content: string;
  originCommentId: string;
  parentCommentId?: string | null;
  commentUserName: string;
  commentDate: string;
  reactionCount: number;
  replyCount: number;
  commentSentimentType: number;
  mediaEffectSummary?: string;
  authorImageUrl?: string;
  replies?: Comment[];
  totalComments?: number;
}

interface PaginationSet<T> {
  pageIndex: number;
  count: number;
  totalPages: number;
  totalCount: number;
  items: T[];
  mediaEffectSummary?: string;
}

interface BaseCommentProps {
  postId: string;
  platform: 'youtube' | 'facebook' | 'tiktok';
}

const sentimentColors = {
  0: 'green',
  1: 'orange',
  2: 'red',
};

const sentimentLabels = {
  0: 'Tích cực',
  1: 'Trung lập',
  2: 'Tiêu cực',
};

const BaseCommentComponent: React.FC<BaseCommentProps> = ({ postId, platform }) => {
  const [drawerOpen, setDrawerOpen] = useState(false);
  const [typingReady, setTypingReady] = useState(false);
  const [mediaEffectSummary, setMediaEffectSummary] = useState<string | null>(null);
  const [hasRequestedSummary, setHasRequestedSummary] = useState(false);
  const [sortField, setSortField] = useState<'CommentDate' | 'ReactionCount'>('CommentDate');
  const [sortOrder, setSortOrder] = useState<'asc' | 'desc'>('desc');
  const [selectedSentiment, setSelectedSentiment] = useState<number | undefined>(undefined);
  const [isProcessingMediaEffect, setIsProcessingMediaEffect] = useState(false);
  const [commentsData, setCommentsData] = useState<PaginationSet<Comment>>({
    pageIndex: 1,
    count: 0,
    totalPages: 1,
    totalCount: 0,
    items: [],
  });
  const [loading, setLoading] = useState(false);
  const [expandedReplies, setExpandedReplies] = useState<Record<string, boolean>>({});

  const loadingIcon = <LoadingOutlined style={{ fontSize: 15 }} spin />;

  // Đếm số reply thực tế có trong dữ liệu (đệ quy cho Facebook)
  const countActualReplies = (comment: Comment): number => {
    if (!comment.replies || comment.replies.length === 0) {
      return 0;
    }

    if (platform === 'youtube' || platform === 'tiktok') {
      // Chỉ đếm 1 cấp
      return comment.replies.length;
    } else {
      // Facebook: đếm đệ quy tất cả các cấp
      let totalReplies = comment.replies.length;
      comment.replies.forEach(reply => {
        totalReplies += countActualReplies(reply);
      });
      return totalReplies;
    }
  };

  // Hàm fetch kết quả MediaEffect sau khi nhận SignalR
  const fetchMediaEffectResult = useCallback(async () => {
    try {
      const res = await axiosInstance.get(`/MediaEffectSummary/${postId}`);
      const { summary, isReady } = res.data;

      if (isReady && summary) {
        setMediaEffectSummary(summary);
        setTypingReady(true);
      } else {
        setMediaEffectSummary('Không có dữ liệu phân tích. Vui lòng kiểm tra API của bạn.');
        setTypingReady(true);
      }
    } catch (err) {
      setMediaEffectSummary('Đã xảy ra lỗi khi lấy kết quả phân tích.');
      setTypingReady(true);
    }
  }, [postId]);

  // Hook lắng nghe SignalR cho MediaEffect
  const handleSignalRNotification = useCallback(
    (notification) => {
      const { status, message: msg, data, statusCode } = notification;
      const postIdFromSignalR = data?.requestId || data?.postId || data?.PostId;
      const effectiveStatus =
        status || (statusCode === 200 || statusCode === '200' ? 'completed' : 'error');

      if (postIdFromSignalR && postIdFromSignalR !== postId) {
        return;
      }

      switch (effectiveStatus) {
        case 'processing':
          setIsProcessingMediaEffect(true);
          setTypingReady(false);
          break;

        case 'completed':
          setIsProcessingMediaEffect(false);
          setDrawerOpen(true);
          const summaryResult = data?.result || data?.Result;
          if (summaryResult) {
            setMediaEffectSummary(summaryResult);
            setTimeout(() => setTypingReady(true), 300);
          } else {
            fetchMediaEffectResult();
          }
          break;

        case 'error':
          setIsProcessingMediaEffect(false);
          setDrawerOpen(true);
          setMediaEffectSummary('Đã xảy ra lỗi khi phân tích dữ liệu.');
          setTypingReady(true);
          break;

        default:
          if (statusCode === 200 || statusCode === '200') {
            setIsProcessingMediaEffect(false);
            setDrawerOpen(true);
            fetchMediaEffectResult();
          }
      }
    },
    [postId, fetchMediaEffectResult]
  );

  usePostByMediaEffect(handleSignalRNotification);

  const animatedText = useTypingEffect(
    typingReady && mediaEffectSummary
      ? mediaEffectSummary
      : isProcessingMediaEffect
        ? `Đang xử lí dữ liệu từ bình luận...`
        : `Đang xử lí dữ liệu từ bình luận...`,
    30
  );

  const fetchComments = async (page = 1) => {
    setLoading(true);
    try {
      const res = await axiosInstance.post<PaginationSet<Comment>>(
        `/comments/listing`,
        {
          pageIndex: page,
          pageSize: 10,
          postId: postId,
          sortField,
          sortOrder,
          commentSentiment: selectedSentiment,
        }
      );

      setCommentsData(res.data);
      setMediaEffectSummary(res.data.mediaEffectSummary || null);
    } catch (err) {
      console.error('Lỗi khi lấy comment:', err);
    } finally {
      setLoading(false);
    }
  };

  const toggleReplies = (commentId: string) => {
    setExpandedReplies((prev) => ({
      ...prev,
      [commentId]: !prev[commentId],
    }));
  };

  const handlePageChange = (page: number) => {
    fetchComments(page);
  };

  const handleShowMediaEffect = async () => {
    setTypingReady(false);

    if (mediaEffectSummary) {
      setDrawerOpen(true);
      setTimeout(() => setTypingReady(true), 300);
      return;
    }

    if (commentsData.mediaEffectSummary) {
      setMediaEffectSummary(commentsData.mediaEffectSummary);
      setDrawerOpen(true);
      setTimeout(() => setTypingReady(true), 300);
      return;
    }

    try {
      const checkRes = await axiosInstance.get(`/MediaEffectSummary/${postId}`);
      const { summary, isReady } = checkRes.data;

      if (isReady && summary) {
        setMediaEffectSummary(summary);
        setDrawerOpen(true);
        setTimeout(() => setTypingReady(true), 300);
        return;
      }
    } catch (checkErr) {
      // Continue to next case
    }

    if (!hasRequestedSummary) {
      try {
        setIsProcessingMediaEffect(true);
        const res = await axiosInstance.post(`/MediaEffectSummary`, { postId });
        const requestId = res.data?.data?.requestId || res.data?.data;
        setHasRequestedSummary(true);
      } catch (err: any) {
        setIsProcessingMediaEffect(false);
        if (err.response && [401, 403].includes(err.response.status)) {
          return;
        }
        setDrawerOpen(true);
        setMediaEffectSummary('Đã xảy ra lỗi khi gửi yêu cầu phân tích.');
        setTypingReady(true);
      }
    } else {
      setDrawerOpen(true);
      fetchMediaEffectResult();
    }
  };

  useEffect(() => {
    if (postId) {
      fetchComments(1);
    }
  }, [postId, sortField, sortOrder, selectedSentiment]);

  useEffect(() => {
    if (postId) {
      setHasRequestedSummary(false);
      setMediaEffectSummary(null);
      setTypingReady(false);
      setIsProcessingMediaEffect(false);
    }
  }, [postId]);

  function MediaEffectSummary({ summary }: { summary: string }) {
    return (
      <div className="markdown-summary">
        <ReactMarkdown>{summary}</ReactMarkdown>
      </div>
    );
  }

  function useTypingEffect(text: string, speed = 100) {
    const [displayedText, setDisplayedText] = useState('');
    const indexRef = useRef(0);
    const timeoutRef = useRef<NodeJS.Timeout>();

    useEffect(() => {
      if (!text) {
        setDisplayedText('');
        indexRef.current = 0;
        return;
      }

      setDisplayedText('');
      indexRef.current = 0;

      const typeCharacter = () => {
        if (indexRef.current < text.length) {
          setDisplayedText(text.substring(0, indexRef.current + 1));
          indexRef.current++;
          timeoutRef.current = setTimeout(typeCharacter, speed);
        }
      };

      timeoutRef.current = setTimeout(typeCharacter, speed);

      return () => {
        if (timeoutRef.current) clearTimeout(timeoutRef.current);
      };
    }, [text, speed]);

    return displayedText;
  }

  // Render comment với logic khác nhau cho từng platform
  const renderComment = (comment: Comment, isReply = false, depth = 0) => {
    const actualReplyCount = countActualReplies(comment);
    const maxDepth = platform === 'facebook' ? 5 : 1; // Facebook cho phép nhiều cấp, YouTube/TikTok chỉ 1 cấp

    return (
      <div key={comment.id}>
        <div
          style={{
            padding: '12px 16px',
            marginBottom: '8px',
            background: isReply ? '#f9f9f9' : 'white',
            borderRadius: '8px',
            borderLeft: isReply ? '3px solid #1890ff' : 'none',
            marginLeft: isReply ? `${depth * 32}px` : '0',
            border: '1px solid #f0f0f0',
          }}
        >
          <div
            style={{
              display: 'flex',
              alignItems: 'flex-start',
              gap: 12,
              marginBottom: 8,
            }}
          >
            <Avatar src={comment.authorImageUrl} size="small">
              {comment.commentUserName?.charAt(0)?.toUpperCase()}
            </Avatar>
            <div style={{ flex: 1 }}>
              <div
                style={{
                  display: 'flex',
                  alignItems: 'center',
                  gap: 8,
                  marginBottom: 4,
                }}
              >
                <Typography.Text strong>{comment.commentUserName}</Typography.Text>
                <Tag
                  color={
                    sentimentColors[
                      comment.commentSentimentType as keyof typeof sentimentColors
                    ]
                  }
                  size="small"
                >
                  {
                    sentimentLabels[
                      comment.commentSentimentType as keyof typeof sentimentLabels
                    ]
                  }
                </Tag>
                <Typography.Text type="secondary" style={{ fontSize: 12 }}>
                  {new Date(comment.commentDate).toLocaleString('vi-VN')}
                </Typography.Text>
              </div>
              <Typography.Paragraph style={{ margin: 0, marginBottom: 8 }}>
                {comment.content}
              </Typography.Paragraph>
              <div style={{ display: 'flex', alignItems: 'center', gap: 16 }}>
                <Space>
                  <LikeOutlined />
                  <Typography.Text>{comment.reactionCount}</Typography.Text>
                </Space>
                {actualReplyCount > 0 && (
                  <Space>
                    <MessageOutlined />
                    <Typography.Text>{actualReplyCount} phản hồi</Typography.Text>
                    <Button
                      type="link"
                      size="small"
                      onClick={() => toggleReplies(comment.id)}
                    >
                      {expandedReplies[comment.id] ? 'Ẩn' : 'Hiện'}
                    </Button>
                  </Space>
                )}
              </div>
            </div>
          </div>
        </div>

        {/* Render replies với depth control */}
        {expandedReplies[comment.id] && comment.replies && depth < maxDepth && (
          <div style={{ marginTop: 8 }}>
            {comment.replies.map((reply) => 
              renderComment(reply, true, depth + 1)
            )}
          </div>
        )}
      </div>
    );
  };

  // Component cho filter controls
  const FilterControls = () => (
    <div
      style={{
        padding: '12px 0px',
        marginBottom: '16px',
      }}
    >
      <div style={{ display: 'flex', gap: 16, alignItems: 'center' }}>
        <div style={{ minWidth: 200 }}>
          <Typography.Text style={{ marginRight: 9 }}>Sắc thái:</Typography.Text>
          <Select
            value={selectedSentiment}
            onChange={setSelectedSentiment}
            placeholder="Tất cả"
            style={{ width: 120 }}
            size="small"
          >
            <Select.Option value={undefined}>Tất cả</Select.Option>
            <Select.Option value={0}>
              <span>Tích cực</span>
            </Select.Option>
            <Select.Option value={1}>
              <span>Trung lập</span>
            </Select.Option>
            <Select.Option value={2}>
              <span>Tiêu cực</span>
            </Select.Option>
          </Select>
        </div>

        <div style={{ minWidth: 250 }}>
          <Typography.Text style={{ marginRight: 8 }}>Sắp xếp:</Typography.Text>
          <Select
            value={`${sortField}_${sortOrder}`}
            onChange={(value) => {
              const [field, order] = value.split('_');
              setSortField(field as 'CommentDate' | 'ReactionCount');
              setSortOrder(order as 'asc' | 'desc');
            }}
            style={{ width: 180 }}
            size="small"
          >
            <Select.Option value="CommentDate_desc">Mới nhất</Select.Option>
            <Select.Option value="CommentDate_asc">Cũ nhất</Select.Option>
            <Select.Option value="ReactionCount_desc">Nhiều tương tác nhất</Select.Option>
            <Select.Option value="ReactionCount_asc">Ít tương tác nhất</Select.Option>
          </Select>
        </div>
      </div>
    </div>
  );

  const getPlatformTitle = () => {
    switch (platform) {
      case 'youtube': return 'YouTube';
      case 'facebook': return 'Facebook';
      case 'tiktok': return 'TikTok';
      default: return '';
    }
  };

  return (
    <>
      <Spin spinning={loading}>
        {commentsData.items.length === 0 ? (
          <Empty description="Không có bình luận nào" />
        ) : (
          <div style={{ height: 500, overflow: 'auto', paddingRight: 8 }}>
            <div
              style={{
                position: 'sticky',
                top: 0,
                background: 'white',
                zIndex: 10,
                padding: '8px 0',
                marginBottom: 14,
                display: 'flex',
                alignItems: 'center',
                justifyContent: 'space-between',
              }}
            >
              <Typography.Text strong>
                Tổng số bình luận {getPlatformTitle()} (gồm cả phản hồi):{' '}
                {commentsData?.items?.[0]?.totalComments?.toLocaleString() || 0}
              </Typography.Text>
              <Button
                type="primary"
                onClick={handleShowMediaEffect}
                loading={isProcessingMediaEffect}
                disabled={isProcessingMediaEffect}
                style={{ padding: 18, borderRadius: 5 }}
              >
                {isProcessingMediaEffect
                  ? 'Đang phân tích...'
                  : 'Xem phân tích truyền thông'}
              </Button>
            </div>

            <FilterControls />

            <div style={{ padding: '0 8px' }}>
              {commentsData.items.map((comment) => renderComment(comment))}
            </div>

            <div
              style={{
                position: 'sticky',
                bottom: 0,
                background: 'white',
                padding: '4px 0',
                borderTop: '1px solid #f0f0f0',
                textAlign: 'right',
              }}
            >
              <Pagination
                current={commentsData.pageIndex}
                total={commentsData.totalCount}
                pageSize={10}
                onChange={handlePageChange}
                showSizeChanger={false}
              />
            </div>
          </div>
        )}
      </Spin>

      <Drawer
        title={
          <div style={{ display: 'flex', alignItems: 'center', gap: 8 }}>
            <BarChartOutlined style={{ fontSize: 20, color: '#1890ff' }} />
            <span>Phân tích hiệu ứng truyền thông {getPlatformTitle()}</span>
          </div>
        }
        placement="right"
        width={460}
        onClose={() => setDrawerOpen(false)}
        open={drawerOpen}
        bodyStyle={{ padding: '24px 16px' }}
      >
        <motion.div
          initial={{ opacity: 0 }}
          animate={{ opacity: 1 }}
          transition={{ duration: 0.6 }}
          style={{
            background: '#f9f9f9',
            padding: 16,
            borderRadius: 8,
            boxShadow: '0 2px 8px rgba(0,0,0,0.05)',
            fontSize: 15,
            lineHeight: 1.8,
            display: 'flex',
            alignItems: 'flex-start',
            gap: 8,
          }}
        >
          {isProcessingMediaEffect ||
          (!typingReady && animatedText === 'Đang xử lí dữ liệu từ bình luận...') ? (
            <>
              <Spin indicator={loadingIcon} />
              &nbsp;<span>Đang phân tích...</span>
            </>
          ) : (
            <div style={{ width: '100%' }}>
              <MediaEffectSummary summary={animatedText} />
            </div>
          )}
        </motion.div>
        <Typography.Paragraph
          className="ai-warning-text"
          style={{ marginTop: 16 }}
        >
          ⚠️ Phân tích của AI có thể gây nhầm lẫn và không hoàn toàn chính xác.
          Hãy kiểm tra thông tin thật kỹ!
        </Typography.Paragraph>
      </Drawer>
    </>
  );
};

export default BaseCommentComponent;