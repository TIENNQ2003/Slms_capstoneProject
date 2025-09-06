import React, { useEffect, useState } from 'react';
import {
  Card,
  Switch,
  TimePicker,
  Button,
  message,
  Space,
  Typography,
  Select,
} from 'antd';
import dayjs from 'dayjs';
import axiosInstance from '../../../configs/AxiosConfig';
import { Option } from 'antd/es/mentions';

const { Title, Text } = Typography;

const SettingNotification: React.FC = () => {
  const [enabled, setEnabled] = useState<boolean>(false);
  const [scheduleTime, setScheduleTime] = useState<string>('08:00');
  const [frequency, setFrequency] = useState<string>('daily');
  const [loading, setLoading] = useState<boolean>(false);

  const fetchSetting = async () => {
    try {
      const res = await axiosInstance.get('/admin/AdminSetting/revenue-email');
      if (res.data.statusCode === '200') {
        const data = res.data.data;
        const enabledSetting = data.find(
          (s: any) => s.type === 'RevenueEmailEnabled'
        );
        const timeSetting = data.find(
          (s: any) => s.type === 'RevenueEmailScheduleTime'
        );
        const freqSetting = data.find(
          (s: any) => s.type === 'RevenueEmailFrequency'
        );
        if (freqSetting) setFrequency(freqSetting.content);
        if (enabledSetting) setEnabled(enabledSetting.content === 'true');
        if (timeSetting) setScheduleTime(timeSetting.content);
      }
    } catch (err) {
      console.error(err);
      message.error('Lỗi khi tải cấu hình');
    }
  };

  const handleSave = async () => {
    setLoading(true);
    try {
      const payload = {
        enabled,
        scheduleTime,
        frequency,
      };
      const res = await axiosInstance.put(
        '/admin/AdminSetting/revenue-email',
        payload
      );
      if (res.data.statusCode === '200') {
        message.success('Lưu cài đặt thành công');
      } else {
        message.error('Lưu thất bại');
      }
    } catch (err) {
      console.error(err);
      message.error('Lỗi khi lưu cấu hình');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchSetting();
  }, []);

  return (
    <Card title="Cài đặt gửi email báo cáo doanh thu" style={{ maxWidth: 500 }}>
      <Space direction="vertical" size="large" style={{ width: '100%' }}>
        <div>
          <Text>Bật gửi email định kỳ:</Text>
          <br />
          <Switch
            checked={enabled}
            onChange={setEnabled}
            style={{ marginTop: '20px' }}
          />
        </div>

        <div>
          <Text>Thời gian gửi (mỗi ngày):</Text>
          <br />
          <TimePicker
            value={dayjs(scheduleTime, 'HH:mm')}
            onChange={(value) =>
              setScheduleTime(value?.format('HH:mm') || '00:00')
            }
            format="HH:mm"
          />
        </div>
        <div>
          <Text>Chọn tần suất gửi báo cáo:</Text>
          <br />
          <Select
            value={frequency}
            onChange={setFrequency}
            style={{ width: '100%' }}
            placeholder="Chọn tần suất gửi báo cáo"
          >
            <Option value="daily">📅 Hàng ngày</Option>
            <Option value="weekly">📆 Hàng tuần (vào thứ 2)</Option>
            <Option value="monthly">🗓️ Hàng tháng (vào ngày 1)</Option>
            <Option value="quarterly">📊 Hàng quý</Option>
            <Option value="yearly">🎉 Hàng năm</Option>
          </Select>
        </div>
        <Button type="primary" loading={loading} onClick={handleSave}>
          Lưu thay đổi
        </Button>
      </Space>
    </Card>
  );
};

export default SettingNotification;
