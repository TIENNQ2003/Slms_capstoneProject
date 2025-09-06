import React, { useState } from 'react';
import {
  Modal,
  Form,
  Input,
  InputNumber,
  DatePicker,
  Button,
  message,
  Select,
} from 'antd';
import dayjs from 'dayjs';
import axiosInstance from '../../../configs/AxiosConfig';

interface ApiKeyCreateProps {
  open: boolean;
  onClose: () => void;
  onSuccess: () => void;
}

export const ApiKeyCreate: React.FC<ApiKeyCreateProps> = ({
  open,
  onClose,
  onSuccess,
}) => {
  const [form] = Form.useForm();
  const [loading, setLoading] = useState(false);

  const handleCancel = () => {
    form.resetFields();
    onClose();
  };

  const handleSubmit = async () => {
    try {
      const values = await form.validateFields();
      const body = {
        platform: values.platform,
        Type: values.type, // từ select value 0|1
        QuotaLimit: values.quotaLimit,
        ExpiresAt: values.expiresAt ? values.expiresAt.toISOString() : null,
        ResetCycle: values.resetCycle,
        Note: values.note,
        CreatedDate: values.createdDate ? values.createdDate.toISOString() : null,
        apiKey: values.apiKey,
        paymentLink: values.paymentLink,
        usageLink: values.usageLink,
      };

      setLoading(true);
      await axiosInstance.post('/admin/api-key', body);
      message.success('Tạo Api thành công!');
      form.resetFields();
      onSuccess();
      onClose();
    } catch (error) {
      console.error(error);
      message.error('Lỗi khi tạo Api');
    } finally {
      setLoading(false);
    }
  };

  return (
    <Modal
      title="Thêm mới Api"
      open={open}
      onCancel={handleCancel}
      footer={[
        <Button key="cancel" onClick={handleCancel}>
          Hủy
        </Button>,
        <Button
          key="submit"
          type="primary"
          loading={loading}
          onClick={handleSubmit}
        >
          Tạo mới
        </Button>,
      ]}
    >
      <Form form={form} layout="vertical">
        <Form.Item
          label="Tên nền tảng"
          name="platform"
          rules={[{ required: true, message: 'Vui lòng nhập tên nền tảng!' }]}
        >
          <Input placeholder="Ví dụ: Tiktok, Youtube" />
        </Form.Item>

        <Form.Item
          label="Tên Api"
          name="note"
        >
          <Input placeholder='Nhập tên của api' />
        </Form.Item>

        <Form.Item
          label="Đơn vị tính"
          name="type"
          rules={[{ required: true, message: 'Vui lòng chọn đơn vị!' }]}
        >
          <Select placeholder="Chọn loại đơn vị">
            <Select.Option value={0}>Request</Select.Option>
            <Select.Option value={1}>Quota</Select.Option>
            <Select.Option value={2}>Result</Select.Option>
            <Select.Option value={3}>Token</Select.Option>
          </Select>
        </Form.Item>

        <Form.Item
          label="Số lượt giới hạn"
          name="quotaLimit"
          rules={[{ required: true, message: 'Vui lòng nhập giới hạn!' }]}
        >
          <InputNumber min={0} style={{ width: '100%' }} />
        </Form.Item>

        <Form.Item
          label="Ngày hết hạn"
          name="expiresAt"
          rules={[{ required: true, message: 'Vui lòng chọn ngày hết hạn!' }]}
        >
          <DatePicker style={{ width: '100%' }} />
        </Form.Item>

        <Form.Item
          label="Ngày tạo"
          name="createdDate"
          rules={[{ required: true, message: 'Vui lòng chọn ngày tạo!' }]}
        >
          <DatePicker style={{ width: '100%' }} />
        </Form.Item>

        <Form.Item
          label="Làm mới api theo"
          name="resetCycle"
          rules={[{ required: true, message: 'Vui lòng chọn làm mới api!' }]}
        >
          <Select>
            <Select.Option value={0} selected>Ngày</Select.Option>
            <Select.Option value={1}>Tháng</Select.Option>
          </Select>
        </Form.Item>

        <Form.Item
          label="Mã api"
          name="apiKey"
          rules={[{ required: true, message: 'Vui lòng nhập mã api!' }]}
        >
          <Input />
        </Form.Item>

        <Form.Item
          label="Đường dẫn tới trang thanh toán api"
          name="paymentLink"
          rules={[{ required: true, message: 'Vui lòng nhập đường dẫn!' }]}
        >
          <Input />
        </Form.Item>
        <Form.Item
          label="Đường dẫn tới trang mức sử dụng api"
          name="usageLink"
          rules={[{ required: true, message: 'Vui lòng nhập đường dẫn!' }]}
        >
          <Input />
        </Form.Item>
      </Form>
    </Modal>
  );
};
