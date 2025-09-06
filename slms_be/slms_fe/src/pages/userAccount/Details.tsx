import { Button, Col, Form, Input, Row, message, Spin, Upload } from 'antd';
import { SaveOutlined, UploadOutlined } from '@ant-design/icons';
import { useEffect, useState } from 'react';
import { Card } from '../../components';
import axiosInstance from '../../configs/AxiosConfig';
import anonymousAvatar from '../../assets/anonymous_avatar.jpg';
import { extractPublicId } from '../../helper/Auth';

type ProfileData = {
  data: {
    id: string;
    email: string;
    phone: string;
    fullName: string;
    address: string;
    imageUrl: string;
  };
};

export const UserProfileDetailsPage = () => {
  const [form] = Form.useForm();

  const [loading, setLoading] = useState<boolean>(true);

  const [submitting, setSubmitting] = useState<boolean>(false);

  const [uploading, setUploading] = useState<boolean>(false);

  const [previewImageUrl, setPreviewImageUrl] = useState<string>('');

  const [currentImageUrl, setCurrentImageUrl] = useState<string>('');

  const fetchProfile = async () => {
    try {
      const response = await axiosInstance.get<ProfileData>('/auth/profile');

      form.setFieldsValue(response.data.data);

      setCurrentImageUrl(response.data.data.imageUrl || '');
    } catch (error) {
      message.error('Có lỗi đã xảy ra khi lấy thông tin hồ sơ');
      throw error;
    } finally {
      setLoading(false);
    }
  };

  const handleUploadImage = async (file: File): Promise<string | null> => {
    try {
      setUploading(true);
      const formData = new FormData();

      formData.append('file', file);

      const oldImageUrl = form.getFieldValue('imageUrl');

      const oldPublicId = extractPublicId(oldImageUrl);

      const response = await axiosInstance.post(
        `/auth/upload-cloudinary${
          oldPublicId ? `?oldPublicId=${oldPublicId}` : ''
        }`,
        formData,
        {
          headers: {
            'Content-Type': 'multipart/form-data',
          },
        }
      );

      return response.data.url || null;
    } catch (error) {
      message.error('Có lỗi đã xảy ra khi cập nhật ảnh');
      return null;
    } finally {
      setUploading(false);
    }
  };

  const handleUpdateProfile = async () => {
    try {
      setSubmitting(true);
      const values = form.getFieldsValue();
      const imageUrl = previewImageUrl || currentImageUrl; // ưu tiên ảnh mới nếu có

      const response = await axiosInstance.patch('/auth/profile', {
        fullName: values.fullName,
        address: values.address,
        imageUrl: imageUrl,
      });

      if (response.data.statusCode === 200) {
        message.success('Cập nhật hồ sơ thành công');
        setCurrentImageUrl(imageUrl); // cập nhật ảnh chính thức
        setPreviewImageUrl(''); // reset preview
        fetchProfile();
      }
    } catch (error) {
      message.error('Có lỗi đã xảy ra khi cập nhật hồ sơ');
      throw error;
    } finally {
      setSubmitting(false);
    }
  };

  useEffect(() => {
    fetchProfile();
  }, []);

  return (
    <Card>
      {loading ? (
        <Spin />
      ) : (
        <Form
          form={form}
          layout="vertical"
          onFinish={handleUpdateProfile}
          autoComplete="on"
          requiredMark={false}
        >
          <Row gutter={[16, 0]}>
            <Col span={12}>
              <Form.Item label="Email" name="email">
                <Input disabled />
              </Form.Item>
            </Col>
            <Col span={12}>
              <Form.Item label="Số điện thoại" name="phone">
                <Input disabled />
              </Form.Item>
            </Col>
            <Col span={12}>
              <Form.Item
                label="Họ và tên"
                name="fullName"
                rules={[{ required: true, message: 'Vui lòng nhập họ và tên' }]}
              >
                <Input />
              </Form.Item>
            </Col>
            <Col span={12}>
              <Form.Item
                label="Địa chỉ"
                name="address"
                rules={[{ required: true, message: 'Vui lòng nhập địa chỉ' }]}
              >
                <Input />
              </Form.Item>
            </Col>
            <Col style={{ marginBottom: 20 }} span={12}>
              <div>Ảnh:</div>
              <div style={{ position: 'relative', width: 120, height: 140 }}>
                <img
                  src={
                    previewImageUrl
                      ? previewImageUrl
                      : currentImageUrl || anonymousAvatar
                  }
                  alt="Ảnh đại diện"
                  style={{
                    width: 120,
                    height: 140,
                    borderRadius: '10%',
                    objectFit: 'cover',
                    border: '1px solid #ddd',
                  }}
                />
                {uploading && (
                  <div
                    style={{
                      position: 'absolute',
                      inset: 0,
                      display: 'flex',
                      alignItems: 'center',
                      justifyContent: 'center',
                      background: 'rgba(255,255,255,0.6)',
                      borderRadius: '10%',
                    }}
                  >
                    <Spin size="small" />
                  </div>
                )}
              </div>
              <Upload
                style={{ marginTop: 20 }}
                beforeUpload={async (file) => {
                  const imageUrl = await handleUploadImage(file);
                  if (imageUrl) {
                    setPreviewImageUrl(imageUrl); // chỉ preview tạm thời
                  }
                  return false; // chặn upload mặc định
                }}
                accept="image/*"
                maxCount={1}
                showUploadList={false}
              >
                <Button icon={<UploadOutlined />}>Chọn ảnh</Button>
              </Upload>
            </Col>
          </Row>
          <Form.Item>
            <Button
              type="primary"
              htmlType="submit"
              icon={<SaveOutlined />}
              loading={submitting}
            >
              Lưu thông tin
            </Button>
          </Form.Item>
        </Form>
      )}
    </Card>
  );
};
