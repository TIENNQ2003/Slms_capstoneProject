import React, { useEffect, useState } from 'react';
import {
  Card,
  Form,
  InputNumber,
  Button,
  message,
  Row,
  Col,
  Typography,
  Spin,
  Tooltip,
} from 'antd';
import { ExclamationCircleOutlined, SaveOutlined } from '@ant-design/icons';
import axiosInstance from '../../../configs/AxiosConfig';

const { Title } = Typography;

interface SettingItem {
  type: string;
  value: number;
}

const SettingSystem: React.FC = () => {
  const [form] = Form.useForm();
  const [settings, setSettings] = useState<SettingItem[]>([]);
  const [loading, setLoading] = useState(false);

  const fetchSettings = async () => {
    setLoading(true);
    try {
      const res = await axiosInstance.get('/admin/AdminSetting/system-setting');
      if (res.data.statusCode === '200') {
        const formatted = (res.data.data || []).map((s: any) => ({
          type: s.type,
          name: s.name,
          description: s.description,
          value: parseInt(s.defaultValue),
        }));
        setSettings(formatted);
        form.setFieldsValue({ settings: formatted });
      } else {
        message.error('Lấy dữ liệu thất bại');
      }
    } catch (error) {
      console.error(error);
      message.error('Có lỗi xảy ra');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchSettings();
  }, []);

  const onFinish = async (values: any) => {
    const payload = {
      settings: values.settings,
    };
    try {
      const res = await axiosInstance.put(
        '/admin/AdminSetting/system-setting',
        payload
      );
      if (res.data.statusCode === '200') {
        message.success('Cập nhật thành công');
        fetchSettings();
      } else {
        message.error(res.data.message || 'Cập nhật thất bại');
      }
    } catch (error) {
      console.error(error);
      message.error('Lỗi khi cập nhật');
    }
  };

  return (
    <Card title={<Title level={4}>Cài đặt hệ thống</Title>} bordered>
      {loading ? (
        <Spin />
      ) : (
        <Form form={form} onFinish={onFinish} layout="vertical">
          {settings.map((setting, index) => (
            <Col xs={24} sm={12} md={12} key={setting.type}>
              <Form.Item
                label={
                  <span>
                    {setting.name}{' '}
                    <Tooltip
                      title={setting.description}
                      overlayInnerStyle={{
                        backgroundColor: '#ffffff',
                        color: '#000000',
                      }}
                    >
                      <span style={{ color: 'black', cursor: 'pointer' }}>
                        <ExclamationCircleOutlined />
                      </span>
                    </Tooltip>
                  </span>
                }
                name={['settings', index, 'value']}
                rules={[
                  { required: true, message: 'Vui lòng nhập giá trị' },
                  { type: 'number', min: 1, message: 'Phải lớn hơn 0' },
                ]}
                initialValue={setting.value}
              >
                <InputNumber
                  min={1}
                  style={{ width: '100%' }}
                  placeholder="Nhập giá trị"
                />
              </Form.Item>
              <Form.Item
                name={['settings', index, 'type']}
                hidden
                initialValue={setting.type}
              />
            </Col>
          ))}
          <Button type="primary" htmlType="submit" icon={<SaveOutlined />}>
            Lưu thay đổi
          </Button>
        </Form>
      )}
    </Card>
  );
};

export default SettingSystem;
