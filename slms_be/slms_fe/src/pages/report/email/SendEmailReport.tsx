import React, { useEffect, useState } from 'react';
import {
  Card,
  Switch,
  InputNumber,
  Select,
  Button,
  Row,
  Col,
  Typography,
  Divider,
  Input,
  Space,
  message,
} from 'antd';
import {
  UserOutlined,
  DeleteOutlined,
  PlusOutlined,
  CheckCircleOutlined,
} from '@ant-design/icons';
import {
  ReportReceiverSetting,
  saveEmailReportSetting,
} from '../../../hooks/Report/emailReport';
import axiosInstance from '../../../configs/AxiosConfig';
import HeaderSearchFilter from '../../../components/Statistics/MaterialComponent/HeaderSearchFilter';
import { useFilterContext } from '../../../components/Statistics/MaterialComponent/StatisticFilterContext';

const { Title, Text } = Typography;
const { Option } = Select;

const defaultReceiverConfig = (): ReportReceiverSetting => ({
  email: '',
  dailyEnabled: false,
  dailyPolicy: 'noEmpty',
  weeklyEnabled: false,
  weeklyPolicy: 'noEmpty',
  crisisAlertEnabled: false,
  crisisVolumePercent: 200,
  crisisReachPercent: 500,
  preferredTopicId: '',
  fromDate: null,
  toDate: null,
});

export const getEmailReportSettings = async () => {
  try {
    const res = await axiosInstance.get('/Report/settings-by-user-id');

    return res.data.items;
  } catch (error) {
    console.error('Error fetching email report settings:', error);
    throw error;
  }
};

const ReportSettings = () => {
  const [extraReceivers, setExtraReceivers] = useState<ReportReceiverSetting[]>(
    [defaultReceiverConfig()]
  );

  const [loading, setLoading] = useState<boolean>(false);

  const { filter, setFilter } = useFilterContext();

  const handleFilterChange = (
    from: string | null,
    to: string | null,
    topicId: string | null,
    topicName?: string | null
  ) => {
    setFilter({
      fromDate: from,
      toDate: to,
      topicId: topicId,
      topicName: topicName || null,
    });
  };

  useEffect(() => {
    const fetchSettings = async () => {
      setLoading(true);
      try {
        const data = await getEmailReportSettings();
        setExtraReceivers(data); // giữ nguyên nếu `data` đúng định dạng
      } catch (error) {
        console.error('Lỗi khi lấy dữ liệu cài đặt:', error);
        message.error('Không thể tải dữ liệu cài đặt gửi báo cáo');
      } finally {
        setLoading(false);
      }
    };

    fetchSettings();
  }, []);

  const handleAddReceiver = () => {
    setExtraReceivers([...extraReceivers, defaultReceiverConfig()]);
  };

  const handleRemoveReceiver = async (index: number) => {
    const emailToRemove = extraReceivers[index]?.email;

    const isExisting = validateEmail(emailToRemove); // chỉ gọi API nếu email hợp lệ

    const updated = [...extraReceivers];
    updated.splice(index, 1);
    setExtraReceivers(updated);

    if (isExisting) {
      try {
        const response = await axiosInstance.delete('/Report/report-receiver', {
          data: { email: emailToRemove },
        });

        if (response.data.statusCode === '200') {
          message.success('Email đã được xóa khỏi danh sách');
        }
      } catch (error) {
        console.error('Lỗi khi xóa email:', error);
        message.error('Không thể xóa email khỏi danh sách.');
      }
    }
  };
  const handleReceiverChange = (
    index: number,
    key: keyof ReportReceiverSetting,
    value: ReportReceiverSetting[keyof ReportReceiverSetting]
  ) => {
    const updated = [...extraReceivers];
    updated[index] = {
      ...updated[index],
      [key]: value as ReportReceiverSetting[typeof key],
    };
    setExtraReceivers(updated);
  };

  const validateEmail = (email: string): boolean => {
    const re = /\S+@\S+\.\S+/;
    return re.test(email);
  };

  const handleSave = async () => {
    for (const receiver of extraReceivers) {
      if (!validateEmail(receiver.email)) {
        message.error(`Email không hợp lệ: ${receiver.email}`);
        return;
      }
    }

    try {
      const payload = {
        receivers: extraReceivers.map((r) => ({
          ...r,
          preferredTopicId: filter.topicId || null,
          fromDate: filter.fromDate || null,
          toDate: filter.toDate || null,
        })),
      };

      const res = await saveEmailReportSetting(payload);
      if (res.statusCode === '200') {
        message.success('Lưu cài đặt gửi báo cáo thành công');
      } else {
        message.error(res.message || 'Lưu thất bại');
      }
    } catch (err) {
      console.error(err);
      message.error('Đã có lỗi xảy ra khi lưu cài đặt');
      throw err;
    }
  };

  return (
    <>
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
        <HeaderSearchFilter onFilterChange={handleFilterChange} />
      </div>
      <Card style={{ borderColor: '#166fe5' }}>
        <Title level={4}>Cài đặt gửi báo cáo qua Email</Title>
        <Text>
          Báo cáo sẽ luôn được gửi về email của bạn. Bạn có thể thêm nhiều người
          nhận phụ bên dưới.
        </Text>

        <Divider />

        {extraReceivers.map((receiver, index) => (
          <Card
            key={index}
            size="small"
            style={{ marginBottom: 16, background: '#f9fafb' }}
          >
            <Row gutter={16}>
              <Col span={24}>
                <Space style={{ width: '100%' }}>
                  <Input
                    placeholder="Email người nhận"
                    value={receiver.email}
                    onChange={(e) =>
                      handleReceiverChange(index, 'email', e.target.value)
                    }
                    prefix={<UserOutlined />}
                    style={{ flex: 1 }}
                  />
                  <Button
                    icon={<DeleteOutlined />}
                    danger
                    onClick={() => handleRemoveReceiver(index)}
                  />
                </Space>
              </Col>
            </Row>

            <Divider style={{ margin: '12px 0' }} />

            <Row gutter={16}>
              <Col span={8}>
                <Text strong style={{ color: '#166fe5' }}>
                  Báo cáo hàng ngày
                </Text>
                <br />
                <Switch
                  checked={receiver.dailyEnabled}
                  onChange={(checked) =>
                    handleReceiverChange(index, 'dailyEnabled', checked)
                  }
                  style={{ marginTop: 8 }}
                />
                <Select
                  value={receiver.dailyPolicy}
                  onChange={(value) =>
                    handleReceiverChange(index, 'dailyPolicy', value)
                  }
                  style={{ width: '90%', marginTop: 8 }}
                >
                  <Option value="noEmpty">Không gửi báo cáo rỗng</Option>
                  <Option value="sendAnyway">Luôn gửi</Option>
                </Select>
              </Col>

              <Col span={8}>
                <Text strong style={{ color: '#166fe5' }}>
                  Báo cáo hàng tuần
                </Text>
                <br />
                <Switch
                  checked={receiver.weeklyEnabled}
                  onChange={(checked) =>
                    handleReceiverChange(index, 'weeklyEnabled', checked)
                  }
                  style={{ marginTop: 8 }}
                />
                <Select
                  value={receiver.weeklyPolicy}
                  onChange={(value) =>
                    handleReceiverChange(index, 'weeklyPolicy', value)
                  }
                  style={{ width: '90%', marginTop: 8 }}
                >
                  <Option value="noEmpty">Không gửi báo cáo rỗng</Option>
                  <Option value="sendAnyway">Luôn gửi</Option>
                </Select>
              </Col>

              {/* <Col span={8}>
                <Text strong style={{ color: '#166fe5' }}>
                  Cảnh báo khủng hoảng
                </Text>
                <br />
                <Switch
                  checked={receiver.crisisAlertEnabled}
                  onChange={(checked) =>
                    handleReceiverChange(index, 'crisisAlertEnabled', checked)
                  }
                  style={{ marginTop: 8 }}
                />
                <Text style={{ display: 'block', marginTop: 12 }}>
                  % thay đổi khối lượng đề cập:
                </Text>
                <InputNumber
                  min={0}
                  value={receiver.crisisVolumePercent}
                  addonAfter="%"
                  onChange={(value) =>
                    handleReceiverChange(index, 'crisisVolumePercent', value)
                  }
                  style={{ width: '100%', marginTop: 4 }}
                />
                <Text style={{ display: 'block', marginTop: 12 }}>
                  % thay đổi phạm vi tiếp cận:
                </Text>
                <InputNumber
                  min={0}
                  value={receiver.crisisReachPercent}
                  addonAfter="%"
                  onChange={(value) =>
                    handleReceiverChange(index, 'crisisReachPercent', value)
                  }
                  style={{ width: '100%', marginTop: 4 }}
                />
              </Col> */}
            </Row>
          </Card>
        ))}

        <Button
          icon={<PlusOutlined />}
          onClick={handleAddReceiver}
          type="primary"
          block
          style={{
            marginBottom: 24,
            width: 200,
            background: '#166fe5',
            color: '#fff',
            borderRadius: '#166fe5',
          }}
        >
          Thêm người nhận mới
        </Button>

        <Row justify="end">
          <Button
            type="primary"
            icon={<CheckCircleOutlined />}
            style={{ background: '#166fe5' }}
            onClick={handleSave}
          >
            Lưu cài đặt
          </Button>
        </Row>
      </Card>
    </>
  );
};

export default ReportSettings;
