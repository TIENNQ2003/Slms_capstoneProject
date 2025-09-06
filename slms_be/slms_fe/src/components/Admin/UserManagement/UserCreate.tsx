import React, { useState } from 'react';
import { Modal, Form, Input, message } from 'antd';
import axiosInstance from '../../../configs/AxiosConfig';

interface Props {
  open: boolean;
  onClose: () => void;
  onSuccess: () => void;
}

export const UserCreate: React.FC<Props> = ({ open, onClose, onSuccess }) => {
  const [form] = Form.useForm();
  const [loading, setLoading] = useState(false);

  const handleSubmit = async () => {
    try {
      const values = await form.validateFields();
      setLoading(true);

      const response = await axiosInstance.post('/Users/CreateUser', values);
      const { statusCode, message: serverMessage } = response.data;

      if (statusCode === '200') {
        message.success(
          'Tạo người dùng thành công, Vui lòng bảo người dùng check mail để nhận mật khẩu đăng nhập!'
        );
        onSuccess();
        onClose();
      } else if (statusCode === '422') {
        message.warning('Người dùng đã tồn tại!');
      } else {
        message.error(serverMessage || 'Đã xảy ra lỗi!');
      }
    } catch (error: any) {
      const msg = error?.response?.data?.message || 'Lỗi khi tạo người dùng';
      message.error(msg);
    } finally {
      setLoading(false);
    }
  };

  return (
    <Modal
      title="Thêm người dùng"
      open={open}
      onCancel={onClose}
      onOk={handleSubmit}
      confirmLoading={loading}
      okText="Tạo"
      cancelText="Hủy"
    >
      <Form form={form} layout="vertical">
        <Form.Item
          label="Email"
          name="email"
          rules={[
            { required: true, message: 'Vui lòng nhập email!' },
            { type: 'email', message: 'Email không hợp lệ!' },
          ]}
        >
          <Input />
        </Form.Item>

        <Form.Item
          label="Số điện thoại"
          name="phone"
          rules={[
            { required: true, message: 'Vui lòng nhập số điện thoại!' },
            {
              // Cho phép 0xxxxxxxxx (10 số) hoặc +84xxxxxxxxx
              pattern: /^(0\d{9}|\+84\d{9})$/,
              message: 'Số điện thoại phải là 0xxxxxxxxx hoặc +84xxxxxxxxx!',
            },
          ]}
          // loại bỏ mọi khoảng trắng người dùng nhập vào
          getValueFromEvent={(e) => e?.target?.value?.replace(/\s+/g, '')}
        >
          <Input placeholder="0xxxxxxxxx hoặc +84xxxxxxxxx" inputMode="tel" />
        </Form.Item>

        <Form.Item
          label="Họ tên"
          name="fullName"
          rules={[{ required: true, message: 'Vui lòng nhập họ tên!' }]}
        >
          <Input />
        </Form.Item>

        <Form.Item
          label="Địa chỉ"
          name="address"
          rules={[{ required: true, message: 'Vui lòng nhập địa chỉ!' }]}
        >
          <Input />
        </Form.Item>

        {/*
<Form.Item
  label="Trạng thái hoạt động"
  name="isActive"
  valuePropName="checked"
>
  <Switch defaultChecked />
</Form.Item>
*/}
      </Form>
    </Modal>
  );
};
