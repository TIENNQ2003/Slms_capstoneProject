import { useCallback, useEffect, useState, useMemo } from 'react';
import {
  Button,
  Empty,
  Input,
  message,
  Modal,
  Space,
  Table,
  Tag,
  Tooltip,
} from 'antd';
import dayjs from 'dayjs';
import {
  FacebookOutlined,
  GlobalOutlined,
  QuestionCircleOutlined,
  SearchOutlined,
  TikTokOutlined,
  YoutubeOutlined,
} from '@ant-design/icons';
import axiosInstance from '../../configs/AxiosConfig';
import CommentFacebook from '../../components/Post/CommentFacebooks';
import CommentTiktoks from '../../components/Post/CommentTiktoks';
import CommentYoutubes from '../../components/Post/CommentYoutubes';
import CommentWebsites from '../../components/Post/CommentWebsites';
import {
  Post,
  FilterBaseState,
  FilterState,
} from '../../types/post/interface/post.interface';
import { usePostsByTopic } from '../../hooks/Post/usePostByTopics';
import { ColumnsType } from 'antd/es/table';
import { getEmbedUrl } from '../../helper/Post';

const { Search } = Input;

const PLATFORM_MAP = {
  0: { name: 'Facebook', color: '#3b5998', icon: <FacebookOutlined /> },
  1: { name: 'Tiktok', color: 'black', icon: <TikTokOutlined /> },
  2: { name: 'Youtube', color: '#ff0000', icon: <YoutubeOutlined /> },
  3: { name: 'Website', color: 'cyan', icon: <GlobalOutlined /> },
} as const;

const SENTIMENT_MAP = {
  2: { text: 'Trung lập', color: '#9e9e9e' },
  0: { text: 'Tích cực', color: 'green' },
  1: { text: 'Tiêu cực', color: 'red' },
  3: { text: 'Chưa có đánh giá', color: 'default' },
} as const;

const MEDIA_EFFECTS_MAP = {
  0: { text: 'Rất thấp', color: '#aa3229' },
  1: { text: 'Thấp', color: 'red' },
  2: { text: 'Trung lập', color: '#9e9e9e' },
  3: { text: 'Cao', color: 'green' },
  4: { text: 'Rất cao', color: '#2ecc71' },
  5: { text: 'Chưa có đánh giá', color: 'default' },
} as const;

export const GetListPostByTopic = ({
  TopicIds,
  visible,
  onCancel,
}: {
  TopicIds: string;
  visible: boolean;
  onCancel: () => void;
}) => {
  const [topicName, setTopicName] = useState('');

  const [selectedPost, setSelectedPost] = useState<Post | null>(null);

  const [commentVisible, setCommentVisible] = useState(false);

  const [expandedRows, setExpandedRows] = useState<Set<string>>(new Set());

  const [searchTitle, setSearchTitle] = useState('');

  const [currentFilters, setCurrentFilters] = useState<FilterState>({});

  const [pagination, setPagination] = useState({ current: 1, pageSize: 10 });

  const [previewVisible, setPreviewVisible] = useState(false);

  const [previewPost, setPreviewPost] = useState<Post | null>(null);

  // Sử dụng useMemo để tránh tạo object mới trong mỗi lần render
  const baseParams: FilterBaseState = useMemo(
    () => ({
      pageIndex: pagination.current,
      pageSize: pagination.pageSize,
      TopicIds,
      SortOrder: 'publishDate',
      SearchTitle: searchTitle.trim() || undefined,
      Platforms: currentFilters.Platforms,
      Sentiments: currentFilters.Sentiments,
      MediaEffects: currentFilters.MediaEffects,
    }),
    [
      pagination, // ✅ thêm nguyên object
      TopicIds,
      searchTitle,
      currentFilters.Platforms,
      currentFilters.Sentiments,
      currentFilters.MediaEffects,
    ]
  );
  const { data, isLoading, isFetching } = usePostsByTopic(baseParams, visible);

  useEffect(() => {
    if (visible && TopicIds) {
      axiosInstance
        .get(`/Topics/${TopicIds}`)
        .then((res) => setTopicName(res.data.name))
        .catch(() => {
          setTopicName('');
          message.error('Có lỗi đã xảy ra khi lấy chuyên đề');
        });
    }
  }, [visible, TopicIds]);

  const toggleExpanded = useCallback((recordId: string) => {
    setExpandedRows((prev) => {
      const newSet = new Set(prev);
      newSet.has(recordId) ? newSet.delete(recordId) : newSet.add(recordId);
      return newSet;
    });
  }, []);

  const handleTableChange = useCallback((paginationInfo: any, filters: any) => {
    const newFilters: FilterState = {};
    if (filters.postPlatform?.length)
      newFilters.Platforms = filters.postPlatform.map(Number);
    if (filters.sentimentType?.length)
      newFilters.Sentiments = filters.sentimentType.map(Number);
    if (filters.mediaEffectType?.length)
      newFilters.MediaEffects = filters.mediaEffectType.map(Number);

    setCurrentFilters(newFilters);
    setPagination({
      current: paginationInfo.current,
      pageSize: paginationInfo.pageSize,
    });
  }, []);

  const handleSearch = useCallback((value: string) => {
    setSearchTitle(value);
    setPagination((prev) => ({ ...prev, current: 1 }));
  }, []);

  const handleModalCancel = useCallback(() => {
    setSearchTitle('');
    setCurrentFilters({});
    setExpandedRows(new Set());
    setPagination({ current: 1, pageSize: 10 }); // Reset pagination
    onCancel();
  }, [onCancel]);

  const renderCommentComponent = () => {
    if (!selectedPost) return null;

    const postId = selectedPost.id;

    switch (selectedPost.postPlatform) {
      case 0:
        return <CommentFacebook postId={postId} />;
      case 1:
        return <CommentTiktoks postId={postId} />;
      case 2:
        return <CommentYoutubes postId={postId} />;
      case 3:
        return <CommentWebsites postId={postId} />;
      default:
        return <Empty description="Chưa hỗ trợ nền tảng này." />;
    }
  };

  const columns: ColumnsType<Post> = [
    {
      title: 'STT',
      width: 70,
      align: 'center',
      render: (_: unknown, __: Post, index: number) =>
        pagination.pageSize * (pagination.current - 1) + index + 1,
    },
    {
      title: 'Tiêu đề',
      dataIndex: 'title',
      width: '25%',
      render: (text: string, record: Post) => {
        const maxLength = 70;
        const isExpanded = expandedRows.has(record.id);
        const isLong = text.length > maxLength;
        const displayText =
          isExpanded || !isLong ? text : text.slice(0, maxLength) + '...';
        return (
          <div>
            <div style={{ whiteSpace: 'normal', wordBreak: 'break-word' }}>
              {displayText}
            </div>
            {isLong && (
              <Button
                type="link"
                size="small"
                onClick={() => toggleExpanded(record.id)}
              >
                {isExpanded ? 'Ẩn bớt' : 'Xem thêm'}
              </Button>
            )}
          </div>
        );
      },
    },
    {
      title: 'Nguồn',
      dataIndex: ['object', 'name'],
      width: 180,
      render: (_: string, record: Post) => {
        const name = record.object?.name || '---';
        return (
          <Tooltip title={name}>
            <Tag color="geekblue" style={{ fontWeight: 500 }}>
              {name.length > 20 ? name.slice(0, 20) + '...' : name}
            </Tag>
          </Tooltip>
        );
      },
    },
    {
      title: 'Nền tảng',
      dataIndex: 'postPlatform',
      filters: [
        { text: 'Facebook', value: 0 },
        { text: 'Tiktok', value: 1 },
        { text: 'Youtube', value: 2 },
        { text: 'Website', value: 3 },
      ],
      filteredValue: currentFilters.Platforms || null,
      render: (platform: number) => {
        const config = PLATFORM_MAP[platform as keyof typeof PLATFORM_MAP] || {
          name: 'Không xác định',
          color: 'default',
          icon: <QuestionCircleOutlined />,
        };
        return (
          <Tag color={config.color} icon={config.icon}>
            {config.name}
          </Tag>
        );
      },
    },
    {
      title: 'Cảm xúc',
      dataIndex: 'sentimentType',
      filters: [
        { text: 'Trung lập', value: 2 },
        { text: 'Tích cực', value: 0 },
        { text: 'Tiêu cực', value: 1 },
      ],
      filteredValue: currentFilters.Sentiments || null,
      render: (sentiment: number) => {
        const config =
          SENTIMENT_MAP[sentiment as keyof typeof SENTIMENT_MAP] ||
          SENTIMENT_MAP[0];
        return <Tag color={config.color}>{config.text}</Tag>;
      },
    },
    {
      title: 'Độ lan tóa',
      dataIndex: 'mediaEffectType',
      width: 140,
      filters: [
        { text: 'Rất thấp', value: 0 },
        { text: 'Thấp', value: 1 },
        { text: 'Trung lập', value: 2 },
        { text: 'Cao', value: 3 },
        { text: 'Rất cao', value: 4 },
      ],
      filteredValue: currentFilters.MediaEffects || null,
      render: (effect: number) => {
        const config =
          MEDIA_EFFECTS_MAP[effect as keyof typeof MEDIA_EFFECTS_MAP] ||
          MEDIA_EFFECTS_MAP[5];
        return <Tag color={config.color}>{config.text}</Tag>;
      },
    },
    {
      title: 'Ảnh',
      width: 130,
      align: 'center',
      render: (_: unknown, record: Post) => {
        const url = record.authorImageUrl;
        const platform = record.postPlatform;

        const platformConfig = PLATFORM_MAP[
          platform as keyof typeof PLATFORM_MAP
        ] || {
          icon: <QuestionCircleOutlined />,
          color: '#d9d9d9',
        };

        return url ? (
          <img
            src={url}
            alt={''}
            style={{ width: 40, height: 40, borderRadius: '50%' }}
          />
        ) : (
          <div
            style={{
              width: 40,
              height: 40,
              borderRadius: '50%',
              backgroundColor: '#f5f5f5',
              display: 'flex',
              alignItems: 'center',
              justifyContent: 'center',
              fontSize: 20,
              color: platformConfig.color,
            }}
            title={platformConfig.name}
          >
            {platformConfig.icon}
          </div>
        );
      },
    },
    {
      title: 'Ngày đăng bài',
      dataIndex: 'publishDate',
      render: (date: string) => dayjs(date).format('DD/MM/YYYY HH:mm'),
    },
    {
      title: 'Hành động',
      render: (record: Post) => (
        <Space>
          <Button
            type="link"
            onClick={() => {
              setSelectedPost(record);
              setCommentVisible(true);
            }}
          >
            Xem chi tiết
          </Button>
          <Button
            type="link"
            onClick={() => {
              record.originUrl
                ? window.open(record.originUrl, '_blank')
                : message.warning('Không có liên kết bản gốc');
            }}
          >
            Xem bản gốc
          </Button>
          <Button
            type="link"
            onClick={() => {
              if (!record.originUrl)
                return message.warning('Không có video để xem');
              setPreviewPost(record);
              setPreviewVisible(true);
            }}
          >
            Xem trước
          </Button>
        </Space>
      ),
    },
  ];

  return (
    <>
      <Modal
        title={`Danh sách các bài đăng theo chuyên đề "${topicName || '---'}"`}
        open={visible}
        onCancel={handleModalCancel}
        footer={null}
        width={1400}
        destroyOnHidden={true}
        bodyStyle={{
          maxHeight: '80vh', // giới hạn chiều cao modal
          overflow: 'auto', // bật scroll dọc khi vượt quá
          padding: 0, // tùy chỉnh padding nếu cần
        }} // Thêm prop này để destroy component khi đóng modal
      >
        <Modal
          open={commentVisible}
          onCancel={() => setCommentVisible(false)}
          title={`Bình luận - ${selectedPost?.title || ''}`}
          footer={null}
          width={900}
          style={{ top: 20 }}
        >
          {renderCommentComponent()}
        </Modal>

        <div style={{ marginBottom: 16 }}>
          <Search
            placeholder="Tìm kiếm theo tiêu đề bài đăng..."
            allowClear
            enterButton={<SearchOutlined />}
            value={searchTitle}
            onChange={(e) => setSearchTitle(e.target.value)}
            onSearch={handleSearch}
            style={{ maxWidth: 300 }}
          />
        </div>

        <Table
          columns={columns}
          dataSource={data?.items || []}
          rowKey="id"
          loading={isLoading || isFetching}
          pagination={{
            current: data?.pageIndex || 1,
            pageSize: data?.pageSize || 10,
            total: data?.totalCount || 0,
            showSizeChanger: true,
            showQuickJumper: true,
            showTotal: (total, range) =>
              `${range[0]}-${range[1]} của ${total} bài đăng`,
            onChange: (page, pageSize) => {
              setPagination({ current: page, pageSize });
            },
          }}
          onChange={handleTableChange}
          scroll={{ x: 1100, y: '60vh' }}
        />
      </Modal>
      <Modal
        open={previewVisible}
        onCancel={() => {
          setPreviewVisible(false);
          setPreviewPost(null); // sẽ unmount iframe
        }}
        title={`Xem trước video - ${previewPost?.title || ''}`}
        footer={null}
        width={800}
        style={{ top: 40 }}
        bodyStyle={{
          padding: 0,
          maxHeight: '80vh', // Giới hạn chiều cao tối đa
          // overflow: 'hidden', // Ẩn scroll của modal body
          overflowY: 'auto',
        }}
        destroyOnClose
      >
        {previewPost?.originUrl && getEmbedUrl(previewPost.originUrl) ? (
          <div
            style={{
              position: 'relative',
              width: '100%',
              height: '70vh', // Sử dụng viewport height thay vì fixed height
              minHeight: 1200, // Chiều cao tối thiểu
              // Giữ chiều cao tối đa như cũ
            }}
          >
            <iframe
              src={getEmbedUrl(previewPost.originUrl)!}
              style={{
                position: 'absolute',
                top: 0,
                left: 0,
                width: '100%',
                height: '100%',
                border: 0,
              }}
              allowFullScreen
              allow="accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture"
              title="Preview"
              scrolling="yes"
            />
          </div>
        ) : (
          <div style={{ textAlign: 'center', padding: 24 }}>
            <p>Trang này không hỗ trợ xem trước trực tiếp.</p>
            <Button
              type="primary"
              href={previewPost?.originUrl}
              target="_blank"
            >
              Mở bài viết trong tab mới
            </Button>
          </div>
        )}
      </Modal>
    </>
  );
};
