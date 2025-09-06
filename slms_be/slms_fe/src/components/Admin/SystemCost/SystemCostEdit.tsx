import React, { useEffect, useState } from 'react';
import { Modal, Form, Input, InputNumber, DatePicker, Button, message } from 'antd';
import dayjs from 'dayjs';
import axiosInstance from '../../../configs/AxiosConfig';

interface SystemCostItem {
  id: string;
  systemName: string;
  systemPlatform: string;
  systemProducer: string;
  currentPackage: string;
  costByMonth: number;
  subcribedDate: string;
  note: string;
}

interface SystemCostEditProps {
  open: boolean;
  onClose: () => void;
  onSuccess: () => void;
  initialData: SystemCostItem;
}

export const SystemCostEdit: React.FC<SystemCostEditProps> = ({
  open,
  onClose,
  onSuccess,
  initialData,
}) => {
  const [form] = Form.useForm();
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    if (initialData) {
      form.setFieldsValue({
        ...initialData,
        subcribedDate: dayjs(initialData.subcribedDate),
      });
    }
  }, [initialData, form]);

  const handleSubmit = async () => {
    try {
      const values = await form.validateFields();
      setLoading(true);

      const body = {
        ...values,
        id: initialData.id,
        subcribedDate: values.subcribedDate.toISOString(),
      };

      await axiosInstance.put(`/admin/SystemCostStatistics/${initialData.id}`, body);
      message.success('Cập nhật chi phí thành công');
      onSuccess();
      onClose();
    } catch (err) {
      message.error('Lỗi khi cập nhật chi phí');
    } finally {
      setLoading(false);
    }
  };

  return (
    <Modal
      title="Cập nhật chi phí hệ thống"
      open={open}
      onCancel={onClose}
      onOk={handleSubmit}
      confirmLoading={loading}
      okText="Cập nhật"
      cancelText="Hủy"
    >
      <Form form={form} layout="vertical">
        <Form.Item label="Tên hệ thống" name="systemName" rules={[{ required: true }]}>
          <Input placeholder="Tiktok Scraping..." />
        </Form.Item>

        <Form.Item label="Nền tảng" name="systemPlatform" rules={[{ required: true }]}>
          <Input placeholder="Tiktok, Facebook, Google..." />
        </Form.Item>

        <Form.Item label="Nhà cung cấp" name="systemProducer" rules={[{ required: true }]}>
          <Input placeholder="RapidAPI, Google, OpenAI..." />
        </Form.Item>

        <Form.Item label="Gói hiện tại" name="currentPackage" rules={[{ required: true }]}>
          <Input placeholder="Free, Pro, Enterprise..." />
        </Form.Item>

        <Form.Item label="Chi phí hàng tháng (VNĐ)" name="costByMonth" rules={[{ required: true }]}>
          <InputNumber
            style={{ width: '100%' }}
            min={0}
            step={1000}
            formatter={(value) => `${value} đ`}
            parser={(value) => value?.replace(/[^\d]/g, '') || ''}
          />
        </Form.Item>

        <Form.Item label="Ngày đăng ký" name="subcribedDate" rules={[{ required: true }]}>
          <DatePicker format="DD/MM/YYYY" style={{ width: '100%' }} />
        </Form.Item>

        <Form.Item label="Ghi chú" name="note">
          <Input.TextArea rows={3} placeholder="Ghi chú thêm nếu cần..." />
        </Form.Item>
      </Form>
    </Modal>
  );
};
