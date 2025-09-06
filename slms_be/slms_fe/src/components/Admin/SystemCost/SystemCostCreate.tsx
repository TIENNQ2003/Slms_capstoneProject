import React, { useState } from 'react';
import { Modal, Form, Input, InputNumber, DatePicker, Button, message } from 'antd';
import dayjs from 'dayjs';
import axiosInstance from '../../../configs/AxiosConfig';

interface SystemCostCreateProps {
  open: boolean;
  onClose: () => void;
  onSuccess: () => void;
}

export const SystemCostCreate: React.FC<SystemCostCreateProps> = ({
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
        systemName: values.systemName,
        systemPlatform: values.systemPlatform,
        systemProducer: values.systemProducer,
        currentPackage: values.currentPackage,
        costByMonth: values.costByMonth,
        subcribedDate: values.subcribedDate.toISOString(),
        note: values.note,
      };

      setLoading(true);
      await axiosInstance.post('/admin/SystemCostStatistics', body);
      message.success('Tạo chi phí hệ thống thành công!');
      form.resetFields();
      onSuccess();
      onClose();
    } catch (error) {
      console.error(error);
      message.error('Lỗi khi tạo chi phí hệ thống');
    } finally {
      setLoading(false);
    }
  };

  return (
    <Modal
      title="Thêm mới chi phí hệ thống"
      open={open}
      onCancel={handleCancel}
      footer={[
        <Button key="cancel" onClick={handleCancel}>
          Hủy
        </Button>,
        <Button key="submit" type="primary" loading={loading} onClick={handleSubmit}>
          Tạo mới
        </Button>,
      ]}
    >
      <Form form={form} layout="vertical">
        <Form.Item
          label="Tên hệ thống"
          name="systemName"
          rules={[{ required: true, message: 'Vui lòng nhập tên hệ thống!' }]}
        >
          <Input placeholder="Ví dụ: Tiktok Scraper" />
        </Form.Item>

        <Form.Item
          label="Nền tảng"
          name="systemPlatform"
          rules={[{ required: true, message: 'Vui lòng nhập nền tảng!' }]}
        >
          <Input placeholder="Ví dụ: Tiktok, Facebook, Gemini, OpenAI..." />
        </Form.Item>

        <Form.Item
          label="Nhà cung cấp"
          name="systemProducer"
          rules={[{ required: true, message: 'Vui lòng nhập nhà cung cấp!' }]}
        >
          <Input placeholder="Ví dụ: RapidAPI, Google, Gemini..." />
        </Form.Item>

        <Form.Item
          label="Gói hiện tại"
          name="currentPackage"
          rules={[{ required: true, message: 'Vui lòng nhập tên gói!' }]}
        >
          <Input placeholder="Ví dụ: Free, Pro, Enterprise..." />
        </Form.Item>

        <Form.Item
          label="Chi phí hàng tháng (VNĐ)"
          name="costByMonth"
          rules={[{ required: true, message: 'Vui lòng nhập chi phí!' }]}
        >
          <InputNumber
            min={0}
            step={1000}
            style={{ width: '100%' }}
            formatter={(value) => `${value} đ`}
            parser={(value) => value?.replace(/[^\d]/g, '') || ''}
          />
        </Form.Item>

        <Form.Item
          label="Ngày đăng ký"
          name="subcribedDate"
          rules={[{ required: true, message: 'Vui lòng chọn ngày đăng ký!' }]}
        >
          <DatePicker format="YYYY-MM-DD" style={{ width: '100%' }} />
        </Form.Item>

        <Form.Item label="Ghi chú" name="note">
          <Input.TextArea rows={3} placeholder="Ghi chú thêm nếu cần..." />
        </Form.Item>
      </Form>
    </Modal>
  );
};
