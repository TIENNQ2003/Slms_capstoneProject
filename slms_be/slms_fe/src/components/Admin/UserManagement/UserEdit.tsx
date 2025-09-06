import React, { useEffect, useState } from 'react';
import { Modal, Form, Input, Switch, message } from 'antd';
import axiosInstance from '../../../configs/AxiosConfig';

interface UserViewModel {
  id: string;
  email: string;
  phone: string;
  fullName: string;
  address: string;
  // isActive: boolean;
}

interface UserEditProps {
  open: boolean;
  onClose: () => void;
  onSuccess: () => void;
  initialData: UserViewModel;
}

export const UserEdit: React.FC<UserEditProps> = ({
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
        email: initialData.email,
        phone: initialData.phone,
        fullName: initialData.fullName,
        address: initialData.address,
        // isActive: initialData.isActive,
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
        password: values.password || '',
      };

      await axiosInstance.put(`/Users/UpdateUser/${initialData.id}`, body);
      message.success('Cập nhật người dùng thành công!');
      onSuccess();
      onClose();
    } catch (error: any) {
      const msg =
        error?.response?.data?.message || 'Lỗi khi cập nhật người dùng';
      message.error(msg);
    } finally {
      setLoading(false);
    }
  };

  return (
    <Modal
      title="Cập nhật người dùng"
      open={open}
      onCancel={onClose}
      onOk={handleSubmit}
      confirmLoading={loading}
      okText="Cập nhật"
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
              pattern: /^(0\d{9}|\+84\d{9})$/,
              message: 'Số điện thoại phải là 0xxxxxxxxx hoặc +84xxxxxxxxx!',
            },
          ]}
          getValueFromEvent={(e) => e?.target?.value?.replace(/\s+/g, '')} // xóa khoảng trắng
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
          rules={[{ required: true, message: 'Vui lòng nhập địa chỉ' }]}
        >
          <Input />
        </Form.Item>

        {/* <Form.Item
          label="Trạng thái hoạt động"
          name="isActive"
          valuePropName="checked"
        >
          <Switch />
        </Form.Item> */}
      </Form>
    </Modal>
  );
};
