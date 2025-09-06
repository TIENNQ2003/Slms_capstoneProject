import React, { useEffect, useState } from 'react';
import { Modal, Spin, Tag, Typography, Space } from 'antd';
import axiosInstance from '../../configs/AxiosConfig';
import { ObjectDetail } from '../../types/object/interface/object';
import { ObjectPlatform } from '../../types/object/enum/ObjectPlatform';
import {
  FacebookFilled,
  YoutubeFilled,
  GlobalOutlined,
} from '@ant-design/icons';
import dayjs from 'dayjs';

const { Text } = Typography;

interface DetailObjectProps {
  visible: boolean;
  objectId: string;
  onClose: () => void;
}

const renderPlatformTag = (platform: number) => {
  switch (platform) {
    case ObjectPlatform.Facebook:
      return (
        <Tag color="#3b5998" icon={<FacebookFilled />}>
          Facebook
        </Tag>
      );
    case ObjectPlatform.Youtube:
      return (
        <Tag color="#ff0000" icon={<YoutubeFilled />}>
          YouTube
        </Tag>
      );
    case ObjectPlatform.Tiktok:
      return <Tag color="#000000">TikTok</Tag>;
    case ObjectPlatform.Website:
      return (
        <Tag color="cyan" icon={<GlobalOutlined />}>
          Website
        </Tag>
      );
    default:
      return <Tag>Không xác định</Tag>;
  }
};

const renderStatusTag = (active: boolean) =>
  active ? (
    <Tag color="green">Hoạt động</Tag>
  ) : (
    <Tag color="red">Không hoạt động</Tag>
  );

const renderTypeTag = (type: string) => (
  <Tag color="geekblue">{type || 'Không xác định'}</Tag>
);

const RowItem = ({
  label,
  children,
}: {
  label: string;
  children: React.ReactNode;
}) => (
  <div
    style={{
      display: 'flex',
      justifyContent: 'space-between',
      marginBottom: 12,
      padding: '8px 12px',
      background: '#fafafa',
      borderRadius: 6,
    }}
  >
    <Text strong>{label}</Text>
    <div>{children}</div>
  </div>
);

const DetailObject: React.FC<DetailObjectProps> = ({
  visible,
  objectId,
  onClose,
}) => {
  const [loading, setLoading] = useState(false);
  const [objectDetail, setObjectDetail] = useState<ObjectDetail | null>(null);

  useEffect(() => {
    const fetchDetail = async () => {
      if (!objectId) return;
      setLoading(true);
      try {
        const res = await axiosInstance.get(
          `/Objects/GetObjectById/${objectId}`
        );
        const raw = res.data.data;
        setObjectDetail({
          ...raw,
          createdDate: raw.createdDate
            ? dayjs(raw.createdDate).format('DD/MM/YYYY')
            : '',
          type: raw.type || raw.Type || '',
          isActive: raw.isActive ?? raw.IsActive ?? raw.is_active ?? true,
        });
      } catch (err) {
        console.error('❌ Lỗi khi lấy chi tiết đối tượng:', err);
      } finally {
        setLoading(false);
      }
    };
    if (visible && objectId) fetchDetail();
    if (!visible) setObjectDetail(null);
  }, [objectId, visible]);

  return (
    <Modal
      title="Chi tiết đối tượng"
      open={visible}
      onCancel={onClose}
      footer={null}
      width={500}
    >
      {loading ? (
        <div style={{ textAlign: 'center', padding: '20px 0' }}>
          <Spin size="large" />
        </div>
      ) : objectDetail ? (
        <Space direction="vertical" style={{ width: '100%' }}>
          <RowItem label="Tên đối tượng">
            <Text>{objectDetail.name || 'Không có dữ liệu'}</Text>
          </RowItem>
          <RowItem label="URL">
            <a
              href={objectDetail.url}
              target="_blank"
              rel="noopener noreferrer"
            >
              {objectDetail.url || 'Không có dữ liệu'}
            </a>
          </RowItem>
          <RowItem label="Nền tảng">
            {renderPlatformTag(objectDetail.objectPlatform)}
          </RowItem>
          <RowItem label="Loại đối tượng">
            {renderTypeTag(objectDetail.type)}
          </RowItem>
          <RowItem label="Ngày tạo">
            <Text>{objectDetail.createdDate || 'Không có dữ liệu'}</Text>
          </RowItem>
          <RowItem label="Trạng thái">
            {renderStatusTag(objectDetail.isActive)}
          </RowItem>
        </Space>
      ) : (
        <div style={{ textAlign: 'center', padding: '10px' }}>
          Không có dữ liệu để hiển thị
        </div>
      )}
    </Modal>
  );
};

export default DetailObject;
