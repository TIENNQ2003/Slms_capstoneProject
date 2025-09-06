import {
    Card,
    Col,
    Flex,
    Row,
    Typography,
    Modal,
    Select,
    Button,
    Tooltip,
    Tag,
} from 'antd';
import {
    YoutubeOutlined,
    GlobalOutlined,
    FacebookOutlined,
    TikTokOutlined,
    ShareAltOutlined,
    CommentOutlined,
    HeartTwoTone,
    EyeTwoTone,
    LikeTwoTone,
    ExclamationCircleFilled,
} from '@ant-design/icons';

import { useState } from 'react';
import dayjs from 'dayjs';
import axios from 'axios';
import { } from './CSS/PostList.css';
import CommentYoutubes from './CommentYoutubes';
import CommentFacebooks from './CommentFacebooks';
import CommentTiktoks from './CommentTiktoks';
import CommentWebsites from './CommentWebsites';
import axiosInstance from '../../configs/AxiosConfig';
const { Title, Text } = Typography;

export interface PostItem {
    id: string;
    title: string;
    content: string;
    publishDate: string;
    originUrl: string;
    postPlatform: number;
    reactionCount: number;
    commentCount: number;
    viewCount: number;
    reshareCount: number;
    sentimentType?: number;
    mediaEffectType?: number;
    mediaCrisisType?: number;
    reactionDetail?: {
        like?: number;
        love?: number;
        haha?: number;
        wow?: number;
        sad?: number;
        angry?: number;
        care?: number;
    };
}

export interface NewListProps {
    items: PostItem[];
    setItems: React.Dispatch<React.SetStateAction<PostItem[]>>;
    viewMode: 'grid' | 'list';
}

const formatNumber = (num: number): string => {
    if (num >= 1_000_000) return `${(num / 1_000_000).toFixed(1)}m`;
    if (num >= 1_000) return `${Math.floor(num / 1_000)}k`;
    return num.toString();
};

const getPlatformIcon = (platform: number) => {
    switch (platform) {
        case 0: // facebook
            return (
                <FacebookOutlined style={{ color: '#1877F2', fontSize: '20px' }} />
            );
        case 1: // tiktok
            return <TikTokOutlined style={{ color: '#000000', fontSize: '20px' }} />;
        case 2: // YouTube
            return <YoutubeOutlined style={{ color: '#FF0000', fontSize: '20px' }} />;
        case 3: // Website
            return <GlobalOutlined style={{ color: '#1890FF', fontSize: '20px' }} />;
        default:
            return <GlobalOutlined />;
    }
};

const renderReactionIcon = (type: string) => {
    switch (type) {
        case 'like':
            return <span>👍</span>;
        case 'love':
            return <span>❤️</span>;
        case 'haha':
            return <span>😂</span>;
        case 'wow':
            return <span>😮</span>;
        case 'sad':
            return <span>😭</span>;
        case 'angry':
            return <span>😡</span>;
        case 'care':
            return <span>🤗</span>;
        default:
            return null;
    }
};

const renderEffectIcon = (mediaEffectType?: number) => {
    switch (mediaEffectType) {
        case 0:
            return (
                <Tag color="#db3123" style={{ width: '121px' }}>
                    Độ lan tỏa: Rất thấp
                </Tag>
            );
        case 1:
            return (
                <Tag color="#ea9053" style={{ width: '121px' }}>
                    Độ lan tỏa: Thấp
                </Tag>
            );
        case 2:
            return (
                <Tag color="rgb(162 162 162)" style={{ width: '121px' }}>
                    Độ lan tỏa: Trung lập
                </Tag>
            );
        case 3:
            return (
                <Tag color="#58d258" style={{ width: '121px' }}>
                    Độ lan tỏa: Cao
                </Tag>
            );
        case 4:
            return (
                <Tag color="#15e115" style={{ width: '121px' }}>
                    Độ lan tỏa: Rất cao
                </Tag>
            );
        default:
            return null;
    }
};
const renderCrisis = (mediaCrisisType?: number) => {
    if (mediaCrisisType === 1 || mediaCrisisType === 2) {
        return (
            <Tooltip
                overlayInnerStyle={{
                    backgroundColor: 'white',
                    boxShadow: '0 2px 8px rgba(0,0,0,0.08)',
                    borderRadius: 8,
                    border: 'none',
                }}
                title={
                    <div style={{ backgroundColor: 'white', color: 'black' }}>
                        {mediaCrisisType === 1 ? (
                            <>
                                <span style={{ color: '#e18c02', fontWeight: 600 }}>
                                    Cảnh báo
                                </span>{' '}
                                – Rủi ro truyền thông
                            </>
                        ) : (
                            <>
                                <span style={{ color: '#f8382e', fontWeight: 600 }}>
                                    Nghiêm trọng
                                </span>{' '}
                                – Khủng hoảng truyền thông
                            </>
                        )}
                    </div>
                }
            >
                <div className={`media-crisis-icon type-${mediaCrisisType}`}>
                    <ExclamationCircleFilled style={{ fontSize: 15 }} />
                </div>
            </Tooltip>
        );
    }
    return null;
};
const getEffectClassName = (mediaEffectType?: number) => {
    if (mediaEffectType === 0 || mediaEffectType === 1) return 'media-effect-neg';
    if (mediaEffectType === 2) return 'media-effect-neu';
    if (mediaEffectType === 3 || mediaEffectType === 4) return 'media-effect-pos';
    if (mediaEffectType === 6) return '';
    return '';
};
const getCrisisCardClassName = (mediaCrisisType?: number) => {
    if (mediaCrisisType === 1) return 'media-crisis-card-warning';
    if (mediaCrisisType === 2) return 'media-crisis-card-major';
    if (mediaCrisisType === 0) return '';
};
// Helper function để lấy top reactions
const getTopReactions = (reactionDetail: any, limit: number = 2) => {
    if (!reactionDetail) return [];

    return Object.entries(reactionDetail)
        .filter(([_, count]) => count && (count as number) > 0)
        .sort((a, b) => (b[1] as number) - (a[1] as number))
        .slice(0, limit);
};

// Helper function để lấy tất cả reactions
const getAllReactions = (reactionDetail: any) => {
    if (!reactionDetail) return [];

    return Object.entries(reactionDetail)
        .filter(([_, count]) => count && (count as number) > 0)
        .sort((a, b) => (b[1] as number) - (a[1] as number));
};

export const PostListNoAuth = ({ items, setItems, viewMode }: NewListProps) => {
    const [selectedIds, setSelectedIds] = useState<string[]>([]);


    if (viewMode === 'list') {
        return (
            <Flex vertical gap="middle">
                {items.map((item) => (
                    <Card
                        className={`custom-card ${getCrisisCardClassName(
                            item.mediaCrisisType
                        )}`}
                        key={item.id}
                        style={{
                            position: 'relative',
                            borderRadius: 8,
                            boxShadow: '0 1px 2px rgba(0, 0, 0, 0.05)',
                            transition: 'box-shadow 0.3s ease',
                            minHeight: 120,
                            overflow: 'hidden',
                        }}
                    >
                        <div style={{ position: 'relative' }}>
                            <div
                                style={{ position: 'absolute', top: '12px', right: '140px' }}
                            >
                                {renderCrisis(item.mediaCrisisType)}
                            </div>
                            {/* Icon hiệu ứng truyền thông */}
                            <div style={{ position: 'absolute', top: 12, right: -8 }}>
                                <div
                                    className={`media-effect ${getEffectClassName(
                                        item.mediaEffectType
                                    )}`}
                                >
                                    {renderEffectIcon(item.mediaEffectType ?? 2)}
                                </div>
                            </div>

                            {/* Nội dung chính */}
                            <Flex vertical gap={8}>
                                <Flex align="center" gap="small">
                                    {getPlatformIcon(item.postPlatform)}
                                    <Text type="secondary" style={{ fontSize: 12 }}>
                                        {dayjs(item.publishDate).format('DD/MM/YYYY HH:mm')}
                                    </Text>
                                </Flex>

                                <Title level={5} style={{ margin: 0 }}>
                                    <a
                                        href={item.originUrl}
                                        style={{
                                            color: '#4646d6',
                                            textDecoration: 'underline',
                                            fontSize: 16,
                                        }}
                                    >
                                        {item.title
                                            ? item.title.split(' ').length > 20
                                                ? item.title.split(' ').slice(0, 20).join(' ') + '...'
                                                : item.title
                                            : '[Không có tiêu đề]'}
                                    </a>
                                </Title>

                                {/* Dòng phản ứng + sentiment */}
                                <Flex justify="space-between" align="center">
                                    <Flex gap="large">
                                        {item.postPlatform === 2 && (
                                            <>
                                                <Flex align="center" gap={4}>
                                                    <EyeTwoTone twoToneColor={'#52c41a'} />
                                                    <Text
                                                        type="secondary"
                                                        title={`${item.viewCount} lượt xem`}
                                                    >
                                                        {formatNumber(item.viewCount)}
                                                    </Text>
                                                </Flex>
                                                <Flex align="center" gap={4}>
                                                    <LikeTwoTone />
                                                    <Text
                                                        type="secondary"
                                                        title={`${item.reactionCount} lượt thích`}
                                                    >
                                                        {formatNumber(item.reactionCount)}
                                                    </Text>
                                                </Flex>
                                                <Flex align="center" gap={4}>
                                                    <CommentOutlined style={{ color: '#1890FF' }} />
                                                    <Text
                                                        type="secondary"
                                                        title={`${item.commentCount} lượt bình luận`}
                                                    >
                                                        {formatNumber(item.commentCount)}
                                                    </Text>
                                                </Flex>
                                            </>
                                        )}
                                        {item.postPlatform === 1 && (
                                            <>
                                                <Flex align="center" gap={4}>
                                                    <EyeTwoTone twoToneColor={'#52c41a'} />
                                                    <Text
                                                        type="secondary"
                                                        title={`${item.viewCount} lượt xem`}
                                                    >
                                                        {formatNumber(item.viewCount)}
                                                    </Text>
                                                </Flex>
                                                <Flex align="center" gap={4}>
                                                    <HeartTwoTone twoToneColor={'#eb2f96'} />
                                                    <Text
                                                        type="secondary"
                                                        title={`${item.reactionCount} lượt thích`}
                                                    >
                                                        {formatNumber(item.reactionCount)}
                                                    </Text>
                                                </Flex>
                                                <Flex align="center" gap={4}>
                                                    <CommentOutlined style={{ color: '#1890FF' }} />
                                                    <Text
                                                        type="secondary"
                                                        title={`${item.commentCount} lượt bình luận`}
                                                    >
                                                        {formatNumber(item.commentCount)}
                                                    </Text>
                                                </Flex>
                                            </>
                                        )}
                                        {item.postPlatform === 0 && item.reactionDetail && (
                                            <>
                                                <Flex align="center" gap={4}>
                                                    <ShareAltOutlined style={{ color: '#595959' }} />
                                                    <Text
                                                        type="secondary"
                                                        title={`${item.reshareCount} lượt chia sẻ`}
                                                    >
                                                        {formatNumber(item.reshareCount)}
                                                    </Text>
                                                </Flex>

                                                {/* Hiển thị top 3 cảm xúc, hover thì hiện tất cả */}
                                                <Tooltip
                                                    overlayStyle={{ maxWidth: 400 }}
                                                    overlayInnerStyle={{
                                                        backgroundColor: 'white',
                                                        boxShadow: '0 2px 8px rgba(0,0,0,0.08)',
                                                        borderRadius: 8,
                                                        border: 'none',
                                                    }}
                                                    title={
                                                        <div
                                                            style={{
                                                                background: 'white',
                                                                padding: 12,
                                                            }}
                                                        >
                                                            <Flex wrap="wrap" gap="small">
                                                                {getAllReactions(
                                                                    typeof item.reactionDetail === 'string'
                                                                        ? JSON.parse(item.reactionDetail)
                                                                        : item.reactionDetail
                                                                ).map(([type, count]) => (
                                                                    <Flex key={type} align="center" gap={4}>
                                                                        {renderReactionIcon(type.toLowerCase())}
                                                                        <Text style={{ color: '#000' }}>
                                                                            {formatNumber(count as number)}
                                                                        </Text>
                                                                    </Flex>
                                                                ))}
                                                            </Flex>
                                                        </div>
                                                    }
                                                >
                                                    <Flex gap="small" align="center">
                                                        {getTopReactions(
                                                            typeof item.reactionDetail === 'string'
                                                                ? JSON.parse(item.reactionDetail)
                                                                : item.reactionDetail
                                                        ).map(([type, count]) => (
                                                            <Flex key={type} align="center" gap={4}>
                                                                {renderReactionIcon(type)}
                                                                <Text type="secondary">
                                                                    {formatNumber(count as number)}
                                                                </Text>
                                                            </Flex>
                                                        ))}
                                                    </Flex>
                                                </Tooltip>
                                                <Flex align="center" gap={4}>
                                                    <CommentOutlined style={{ color: '#1890FF' }} />
                                                    <Text
                                                        type="secondary"
                                                        title={`${item.commentCount} lượt bình luận`}
                                                    >
                                                        {formatNumber(item.commentCount)}
                                                    </Text>
                                                </Flex>
                                            </>
                                        )}
                                    </Flex>
                                    <Flex align="center" gap={12}>
                                        <Select
                                            aria-readonly
                                            value={item.sentimentType}
                                            style={{ width: 100 }}
                                            options={[
                                                {
                                                    value: 0,
                                                    label: (
                                                        <span style={{ color: 'green' }}>Tích cực</span>
                                                    ),
                                                },
                                                {
                                                    value: 1,
                                                    label: <span style={{ color: 'red' }}>Tiêu cực</span>,
                                                },
                                                {
                                                    value: 2,
                                                    label: (
                                                        <span style={{ color: 'gray' }}>Trung lập</span>
                                                    ),
                                                },
                                            ]}
                                        />
                                    </Flex>
                                </Flex>
                            </Flex>
                        </div>
                    </Card>
                ))}
            </Flex>
        );
    }

    // Grid view
    return (
        <Row gutter={[16, 16]}>
            {items.map((item) => (
                <Col xs={24} sm={24} md={24} lg={12} xl={12} xxl={8} key={item.id}>
                    <Card
                        className={`custom-card-2 ${getCrisisCardClassName(
                            item.mediaCrisisType
                        )}`}
                        hoverable
                    >
                        <Flex vertical justify="space-between" style={{ height: '100%' }}>
                            <div>
                                <Flex
                                    justify="space-between"
                                    align="start"
                                    style={{ marginBottom: 10, marginTop: -10 }}
                                >
                                    <Flex align="center" gap={8}>
                                        {getPlatformIcon(item.postPlatform)}
                                        <Text type="secondary" style={{ fontSize: 12 }}>
                                            {dayjs(item.publishDate).format('DD/MM/YYYY')}
                                        </Text>
                                    </Flex>
                                    <div
                                        style={{
                                            position: 'relative',
                                            marginRight: '-7px',
                                            display: 'flex',
                                            justifyContent: 'space-between',
                                        }}
                                    >
                                        <div style={{ marginRight: '20px' }}>
                                            {renderCrisis(item.mediaCrisisType)}
                                        </div>
                                        <div
                                            className={`media-effect ${getEffectClassName(
                                                item.mediaEffectType
                                            )}`}
                                        >
                                            {renderEffectIcon(item.mediaEffectType)}
                                        </div>
                                    </div>
                                </Flex>
                                <Title
                                    level={5}
                                    style={{
                                        margin: '12px 0',
                                        height: 72,
                                        overflow: 'hidden',
                                        display: '-webkit-box',
                                        WebkitLineClamp: 3,
                                        WebkitBoxOrient: 'vertical',
                                    }}
                                >
                                    <a
                                        href={item.originUrl}
                                        target="_blank"
                                        rel="noopener noreferrer"
                                        style={{
                                            color: 'rgb(0 38 166)',
                                            textDecoration: 'underline',
                                            fontSize: 16,
                                        }}
                                    >
                                        {item.title
                                            ? item.title.split(' ').length > 20
                                                ? item.title.split(' ').slice(0, 20).join(' ') + '...'
                                                : item.title
                                            : '[Không có tiêu đề]'}
                                    </a>
                                </Title>
                            </div>

                            <Flex justify="space-between" align="center">
                                <Flex gap="large">
                                    {item.postPlatform === 2 && (
                                        <>
                                            <Flex align="center" gap={4}>
                                                <EyeTwoTone twoToneColor={'#52c41a'} />
                                                <Text
                                                    type="secondary"
                                                    title={`${item.viewCount} lượt xem`}
                                                >
                                                    {formatNumber(item.viewCount)}
                                                </Text>
                                            </Flex>
                                            <Flex align="center" gap={4}>
                                                <LikeTwoTone />
                                                <Text
                                                    type="secondary"
                                                    title={`${item.reactionCount} lượt thích`}
                                                >
                                                    {formatNumber(item.reactionCount)}
                                                </Text>
                                            </Flex>
                                            <Flex align="center" gap={4}>
                                                <CommentOutlined style={{ color: '#1890FF' }} />
                                                <Text
                                                    type="secondary"
                                                    title={`${item.commentCount} lượt bình luận`}
                                                >
                                                    {formatNumber(item.commentCount)}
                                                </Text>
                                            </Flex>
                                        </>
                                    )}
                                    {item.postPlatform === 1 && (
                                        <>
                                            <Flex align="center" gap={4}>
                                                <ShareAltOutlined style={{ color: '#595959' }} />
                                                <Text
                                                    type="secondary"
                                                    title={`${item.reshareCount} lượt chia sẻ`}
                                                >
                                                    {formatNumber(item.reshareCount)}
                                                </Text>
                                            </Flex>
                                            <Flex align="center" gap={4}>
                                                <EyeTwoTone twoToneColor={'#52c41a'} />
                                                <Text
                                                    type="secondary"
                                                    title={`${item.viewCount} lượt xem`}
                                                >
                                                    {formatNumber(item.viewCount)}
                                                </Text>
                                            </Flex>
                                            <Flex align="center" gap={4}>
                                                <HeartTwoTone twoToneColor={'#eb2f96'} />
                                                <Text
                                                    type="secondary"
                                                    title={`${item.reactionCount} lượt thích`}
                                                >
                                                    {formatNumber(item.reactionCount)}
                                                </Text>
                                            </Flex>
                                            <Flex align="center" gap={4}>
                                                <CommentOutlined style={{ color: '#1890FF' }} />
                                                <Text
                                                    type="secondary"
                                                    title={`${item.commentCount} lượt bình luận`}
                                                >
                                                    {formatNumber(item.commentCount)}
                                                </Text>
                                            </Flex>
                                        </>
                                    )}
                                    {item.postPlatform === 0 && item.reactionDetail && (
                                        <>
                                            <Flex align="center" gap={4}>
                                                <ShareAltOutlined style={{ color: '#595959' }} />
                                                <Text
                                                    type="secondary"
                                                    title={`${item.reshareCount} lượt chia sẻ`}
                                                >
                                                    {formatNumber(item.reshareCount)}
                                                </Text>
                                            </Flex>

                                            {/* Hiển thị top 3 cảm xúc, hover thì hiện tất cả */}
                                            <Tooltip
                                                overlayStyle={{ maxWidth: 400 }}
                                                overlayInnerStyle={{
                                                    backgroundColor: 'white',
                                                    boxShadow: '0 2px 8px rgba(0,0,0,0.08)',
                                                    borderRadius: 8,
                                                    border: 'none',
                                                }}
                                                title={
                                                    <div
                                                        style={{
                                                            background: 'white',
                                                            padding: 12,
                                                        }}
                                                    >
                                                        <Flex wrap="wrap" gap="small">
                                                            {getAllReactions(
                                                                typeof item.reactionDetail === 'string'
                                                                    ? JSON.parse(item.reactionDetail)
                                                                    : item.reactionDetail
                                                            ).map(([type, count]) => (
                                                                <Flex key={type} align="center" gap={4}>
                                                                    {renderReactionIcon(type.toLowerCase())}
                                                                    <Text style={{ color: '#000' }}>
                                                                        {formatNumber(count as number)}
                                                                    </Text>
                                                                </Flex>
                                                            ))}
                                                        </Flex>
                                                    </div>
                                                }
                                            >
                                                <Flex gap="small" align="center">
                                                    {getTopReactions(
                                                        typeof item.reactionDetail === 'string'
                                                            ? JSON.parse(item.reactionDetail)
                                                            : item.reactionDetail
                                                    ).map(([type, count]) => (
                                                        <Flex key={type} align="center" gap={4}>
                                                            {renderReactionIcon(type)}
                                                            <Text type="secondary">
                                                                {formatNumber(count as number)}
                                                            </Text>
                                                        </Flex>
                                                    ))}
                                                </Flex>
                                            </Tooltip>
                                            <Flex align="center" gap={4}>
                                                <CommentOutlined style={{ color: '#1890FF' }} />
                                                <Text
                                                    type="secondary"
                                                    title={`${item.commentCount} lượt bình luận`}
                                                >
                                                    {formatNumber(item.commentCount)}
                                                </Text>
                                            </Flex>
                                        </>
                                    )}
                                </Flex>
                                {item.postPlatform != 3 && (
                                    <Select
                                        aria-readonly
                                        disabled
                                        value={item.sentimentType}
                                        style={{ width: 100 }}
                                        options={[
                                            {
                                                value: 0,
                                                label: <span style={{ color: 'green' }}>Tích cực</span>,
                                            },
                                            {
                                                value: 1,
                                                label: <span style={{ color: 'red' }}>Tiêu cực</span>,
                                            },
                                            {
                                                value: 2,
                                                label: <span style={{ color: 'gray' }}>Trung lập</span>,
                                            },
                                        ]}
                                    />
                                )}
                            </Flex>
                        </Flex>
                    </Card>
                </Col>
            ))}
        </Row>
    );
};
