import { Button, Card, Flex, Form, Input, message } from 'antd';
import { useState } from 'react';
import { useMediaQuery } from 'react-responsive';
import axiosInstance from '../../configs/AxiosConfig'; // Thay đổi đường dẫn phù hợp
import { IChangePasswordFormData } from '../../types/user/interface/ChangePassword.interface';

export const ChangePassword = () => {
  const [form] = Form.useForm();
  const [loading, setLoading] = useState(false);

  const isMobile = useMediaQuery({ maxWidth: 600 });

  const [isModalOpen, setIsModalOpen] = useState(false);

  const handleChangePassword = async (values: IChangePasswordFormData) => {
    setLoading(true);

    try {
      const response = await axiosInstance.patch('/auth/change-password', {
        currentPassword: values.currentPassword,
        newPassword: values.newPassword,
      });

      if (
        response.data.statusCode ===
        'Vui lòng nhập mật khẩu hiện tại và mật khẩu mới'
      ) {
        message.error('Vui lòng nhập mật khẩu hiện tại và mật khẩu mới');
        return;
      }

      if (response.data.statusCode === 'Mật khẩu cũ không đúng') {
        message.error('Mật khẩu cũ không đúng');
        return;
      }

      if (response.data.message === 'Mật khẩu mới phải khác mật khẩu cũ') {
        message.error('Mật khẩu mới phải khác mật khẩu cũ');
        return;
      }

      if (response.data.statusCode === '200') {
        message.success('Đổi mật khẩu thành công');
        form.resetFields();
        setIsModalOpen(false);
      }
    } catch (error: any) {
      const errorMessage =
        error.response?.data?.message ||
        'Có lỗi đã xảy ra khi đổi mật khẩu';
      message.error(errorMessage);
    } finally {
      setLoading(false);
    }
  };

  const validatePassword = (_: any, value: string) => {
    if (!value || value.length < 6) {
      return Promise.reject('Mật khẩu phải có ít nhất 6 ký tự');
    }
    return Promise.resolve();
  };

  return (
    <Flex vertical gap="middle">
      <Card title="Đổi mật khẩu">
        <Form
          form={form}
          layout="vertical"
          onFinish={handleChangePassword}
          autoComplete="off"
        >
          <Form.Item
            label="Mật khẩu hiện tại"
            name="currentPassword"
            rules={[
              { required: true, message: 'Vui lòng nhập mật khẩu hiện tại' },
            ]}
          >
            <Input.Password
              style={{ width: '50%' }}
              placeholder="Nhập mật khẩu hiện tại"
              size="large"
            />
          </Form.Item>

          <Form.Item
            label="Mật khẩu mới"
            name="newPassword"
            rules={[
              { required: true, message: 'Vui lòng nhập mật khẩu mới' },
              { validator: validatePassword },
            ]}
          >
            <Input.Password
              style={{ width: '50%' }}
              placeholder="Nhập mật khẩu mới"
              size="large"
            />
          </Form.Item>

          <Form.Item
            label="Nhập lại mật khẩu"
            name="confirmNewPassword"
            dependencies={['newPassword']}
            rules={[
              { required: true, message: 'Vui lòng nhập lại mật khẩu' },
              ({ getFieldValue }) => ({
                validator(_, value) {
                  if (!value || getFieldValue('newPassword') === value) {
                    return Promise.resolve();
                  }
                  return Promise.reject('Mật khẩu xác nhận không khớp');
                },
              }),
            ]}
          >
            <Input.Password
              style={{ width: '50%' }}
              placeholder="Nhập lại mật khẩu"
              size="large"
            />
          </Form.Item>

          <Form.Item>
            <Flex justify={isMobile ? 'center' : 'flex-start'}>
              <Button
                type="primary"
                htmlType="submit"
                loading={loading}
                size="large"
                style={{ minWidth: 150 }}
              >
                Lưu
              </Button>
            </Flex>
          </Form.Item>
        </Form>
      </Card>
    </Flex>
  );
};
