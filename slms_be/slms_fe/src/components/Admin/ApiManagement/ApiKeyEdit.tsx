import React, { useEffect, useState } from 'react';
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

interface ApiKeyItem {
  id: string;
  platform: string;
  type: number; // sửa lại là number
  quotaLimit: number;
  expiresAt: string;
  resetCycle: string;
  note: string;
  apiKey: string;
  paymentLink: string;
  usageLink: string;
}


interface ApiKeyEditProps {
  open: boolean;
  onClose: () => void;
  onSuccess: () => void;
  initialData: ApiKeyItem;
}

export const ApiKeyEdit: React.FC<ApiKeyEditProps> = ({
  open,
  onClose,
  onSuccess,
  initialData,
}) => {
  const [form] = Form.useForm();
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    if (open && initialData) {
      form.setFieldsValue({
        platform: initialData.platform,
        type: initialData.type,
        resetCycle: initialData.resetCycle,
        quotaLimit: initialData.quotaLimit,
        expiresAt: dayjs(initialData.expiresAt),
        note: initialData.note,
        apiKey: initialData.apiKey,
        paymentLink: initialData.paymentLink,
        usageLink: initialData.usageLink
      });
    }
  }, [open, initialData, form]);

  const handleSubmit = async () => {
    try {
      const values = await form.validateFields();

      const body = {
        id: initialData.id,
        platform: values.platform,
        type: values.type,
        resetCycle: values.resetCycle,
        quotaLimit: values.quotaLimit,
        ExpiresAt: values.expiresAt.format('YYYY-MM-DD'),
        note: values.note,
        apiKey: values.apiKey,
        paymentLink: values.paymentLink,
        usageLink: values.usageLink
      };

      setLoading(true);
      await axiosInstance.put(`/admin/api-key/${initialData.id}`, body);
      message.success('Cập nhật API thành công!');
      onSuccess();
      onClose();
    } catch (err) {
      console.error(err);
      message.error('Lỗi khi cập nhật API');
    } finally {
      setLoading(false);
    }
  };

  return (
    <Modal
      title="Cập nhật API"
      open={open}
      onCancel={onClose}
      onOk={handleSubmit}
      confirmLoading={loading}
      okText="Cập nhật"
      cancelText="Hủy"
    >
      <Form form={form} layout="vertical">
        <Form.Item
          label="Tên nền tảng"
          name="platform"
          rules={[{ required: true, message: 'Vui lòng nhập tên nền tảng!' }]}
        >
          <Input placeholder="Tiktok, Youtube" />
        </Form.Item>

        <Form.Item label="Tên Api" name="note">
          <Input.TextArea rows={3} placeholder="Ghi chú (nếu có)" />
        </Form.Item>

        <Form.Item label="Mã Api" name="apiKey" rules={[{ required: true }]}>
          <Input />
        </Form.Item>

        <Form.Item
          label="Đơn vị giới hạn"
          name="type"
          rules={[{ required: true, message: 'Vui lòng chọn đơn vị giới hạn!' }]}
        >
          <Select placeholder="Chọn loại giới hạn">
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
          label="Đường dẫn tới trang thanh toán API"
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
