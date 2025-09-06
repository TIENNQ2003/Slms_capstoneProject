import React, { useState } from 'react';
import {
  Button,
  Checkbox,
  Col,
  Divider,
  Form,
  Input,
  message,
  notification,
  Row,
  Typography,
  // Upload,
  // UploadFile,
} from 'antd';
import { GoogleOutlined } from '@ant-design/icons';
import { useMediaQuery } from 'react-responsive';
import { useGoogleLogin } from '@react-oauth/google';
import axios from 'axios';

import backgroundVideo from '../../assets/sign_in_background.mp4';
import { PATH_AUTH } from '../../constants';
import axiosInstance from '../../configs/AxiosConfig';
import './SignUpForm.css';
import { AUTH_ERROR_MESSAGE } from '../../constants/message-error';
import {
  ApiResponse,
  SignUpFormData,
  SignUpFormProps,
  SignUpGoogle,
} from '../../types/user/interface/signup.interface';
import { AuthProvider } from '../../types/user/enum/user.enum';
// import { extractPublicId } from '../../helper/Auth';

const { Title, Text, Link } = Typography;

export const SignUpForm: React.FC<SignUpFormProps> = ({ onOtpSent }) => {
  const isMobile = useMediaQuery({ maxWidth: 769 });
  const isSmallScreen = useMediaQuery({ maxHeight: 700 });

  const [loading, setLoading] = useState<boolean>(false);
  const [form] = Form.useForm<SignUpFormData>();

  // const DEFAULT_AVATAR_URL =
  //   'https://res.cloudinary.com/dgfkrf2si/image/upload/v1753064645/slms_uploads/307ce493-b254-4b2d-8ba4-d12c080d6651_fxqapv.jpg';

  const handleSubmit = async (values: SignUpFormData): Promise<void> => {
    setLoading(true);
    try {
      //  const fileList = values.imageUrl as UploadFile[];
      //  const file = fileList?.[0]?.originFileObj as File;

      //  if (!file) {
      //    message.error('Bạn cần chọn ảnh!');
      //    return;
      //  }

      //     const formData = new FormData();

      //     formData.append('file', values.imageUrl); // chính là ảnh user chọn

      //     const uploadResponse = await axiosInstance.post(
      //       `/auth/upload-cloudinary`,
      //       formData,
      //       {
      //         headers: { 'Content-Type': 'multipart/form-data' },
      //         validateStatus: (status) => status < 500,
      //       }
      //     );

      //     if (!uploadResponse.data?.imageUrl) {
      //       message.error('Tải ảnh thất bại!');
      //       return;
      //     }

      //     const imageUrl = uploadResponse.data.imageUrl || DEFAULT_AVATAR_URL;

      const payload = {
        ...values,
        provider: AuthProvider.Local,
      };

      const response = await axiosInstance.post<ApiResponse>(
        '/auth/sign-up/request-otp',
        payload,
        { validateStatus: (status) => status < 500 }
      );

      if (response.data.statusCode === '422') {
        const errorCode = response.data?.message;

        if (errorCode === AUTH_ERROR_MESSAGE.PHONE_EXISTED) {
          notification.error({
            message: 'Lỗi đăng ký',
            description: 'Số điện thoại đã tồn tại. Hãy nhập số khác!',
          });
          return;
        }

        if (errorCode === AUTH_ERROR_MESSAGE.EMAIL_EXISTED) {
          notification.error({
            message: 'Lỗi đăng ký',
            description: 'Email này đã tồn tại. Hãy đăng nhập!',
          });
          return;
        }
      }

      if (response.data.statusCode === '200') {
        message.success(response.data.message || 'OTP đã được gửi về email');
        onOtpSent(values);
      }
    } catch (error: any) {
      message.error('Có lỗi xảy ra');
      throw error;
    } finally {
      setLoading(false);
    }
  };

  const googleSignUp = useGoogleLogin({
    onSuccess: async (tokenResponse) => {
      try {
        const accessToken = tokenResponse.access_token;

        const response = await axios.get(
          'https://www.googleapis.com/oauth2/v3/userinfo',
          {
            headers: {
              Authorization: `Bearer ${accessToken}`,
            },
          }
        );

        const userInfo = response.data;

        // const uploadAvatarResponse = await axiosInstance.post(
        //   '/auth/upload-avatar-url-cloudinary',
        //   {
        //     imageUrl: userInfo.picture,
        //     email: userInfo.email,
        //   }
        // );
        // console.log(
        //   '🚀 ~ onSuccess: ~ uploadAvatarResponse:',
        //   uploadAvatarResponse
        // );

        // const cloudinaryImageUrl = uploadAvatarResponse.data.imageUrl;

        const payload: SignUpGoogle = {
          email: userInfo.email,
          Id: userInfo.sub,
          fullname: userInfo.name,
          given_name: userInfo.given_name,
          family_name: userInfo.family_name,
          imageUrl: userInfo.picture,
          // imageUrl: cloudinaryImageUrl,
          locale: userInfo.locale,
          phone: '',
          address: '',
          provider: AuthProvider.Google,
        };

        setLoading(true);

        const requestOtp = await axiosInstance.post<ApiResponse>(
          '/auth/sign-up/request-otp',
          payload,
          { validateStatus: (status) => status < 500 }
        );

        if (requestOtp.data.statusCode === '422') {
          const errorCode = requestOtp.data?.message;

          if (errorCode === AUTH_ERROR_MESSAGE.EMAIL_EXISTED) {
            notification.error({
              message: 'Lỗi đăng ký',
              description: 'Email này đã tồn tại. Hãy đăng nhập!',
            });
            return;
          }

          if (errorCode === AUTH_ERROR_MESSAGE.PHONE_EXISTED) {
            notification.error({
              message: 'Lỗi đăng ký',
              description: 'Số điện thoại đã tồn tại. Hãy nhập số khác!',
            });
            return;
          }
        }

        if (requestOtp.data.statusCode === '200') {
          message.success('Mã OTP đã được gửi!');
          onOtpSent(payload);
        }
      } catch (error) {
        message.error('Đăng ký bằng Gmail thất bại!');
        throw error;
      } finally {
        setLoading(false);
      }
    },
    onError: (error) => {
      console.error('Google login error:', error);
      message.error('Đăng ký bằng Gmail thất bại!');
    },
  });

  const onFinishFailed = (errorInfo: any): void => {
    console.error('Form validation failed:', errorInfo);
  };

  return (
    <div className="signup-container">
      <video autoPlay loop muted className="background-video">
        <source src={backgroundVideo} type="video/mp4" />
        Your browser does not support the video tag.
      </video>

      <div className="signup-content">
        <div
          className={`signup-form-wrapper ${isMobile ? 'mobile' : ''} ${
            isSmallScreen ? 'small-screen' : ''
          }`}
        >
          <div className="signup-header">
            <Title
              className={`signup-title ${
                isSmallScreen ? 'small' : isMobile ? 'mobile' : ''
              }`}
            >
              Tạo tài khoản mới
            </Title>
            <Text className={`signup-subtitle ${isSmallScreen ? 'small' : ''}`}>
              Đã có tài khoản? <Link href={PATH_AUTH.signin}>Đăng nhập</Link>
            </Text>
          </div>

          <div className="social-login-section">
            <Button
              icon={<GoogleOutlined />}
              block
              onClick={googleSignUp}
              size={isSmallScreen ? 'middle' : 'large'}
              className="google-login-btn"
            >
              Đăng ký với Google
            </Button>
          </div>

          <Divider className="signup-divider">Hoặc</Divider>

          <Form
            form={form}
            name="sign-up-form"
            layout="vertical"
            onFinish={handleSubmit}
            onFinishFailed={onFinishFailed}
            autoComplete="off"
            requiredMark={false}
            size={isSmallScreen ? 'small' : 'middle'}
            className="signup-form"
          >
            <Row gutter={[12, 0]}>
              <Col xs={24} sm={12}>
                <Form.Item
                  label="Họ và tên"
                  name="fullname"
                  rules={[
                    { required: true, message: 'Vui lòng điền họ và tên!' },
                    { min: 2, message: 'Họ tên ít nhất 2 ký tự!' },
                  ]}
                  className="form-item"
                >
                  <Input placeholder="Nhập họ và tên" />
                </Form.Item>
              </Col>

              <Col xs={24} sm={12}>
                <Form.Item
                  label="Số điện thoại"
                  name="phone"
                  rules={[
                    { required: true, message: 'Vui lòng điền SĐT!' },
                    {
                      pattern: /^[0-9]{10,11}$/,
                      message: 'Số điện thoại không hợp lệ!',
                    },
                  ]}
                  className="form-item"
                >
                  <Input placeholder="Nhập số điện thoại" />
                </Form.Item>
              </Col>

              <Col xs={24} sm={12}>
                <Form.Item
                  label="Email"
                  name="email"
                  rules={[
                    { required: true, message: 'Vui lòng nhập email!' },
                    { type: 'email', message: 'Email không hợp lệ!' },
                  ]}
                  className="form-item"
                >
                  <Input placeholder="Nhập email" />
                </Form.Item>
              </Col>

              <Col xs={24} sm={12}>
                <Form.Item
                  label="Địa chỉ"
                  name="address"
                  rules={[
                    { required: true, message: 'Vui lòng nhập địa chỉ!' },
                  ]}
                  className="form-item"
                >
                  <Input placeholder="Nhập địa chỉ" />
                </Form.Item>
              </Col>

              <Col xs={24} sm={12}>
                <Form.Item
                  label="Mật khẩu"
                  name="password"
                  rules={[
                    { required: true, message: 'Vui lòng nhập mật khẩu!' },
                    { min: 6, message: 'Mật khẩu ít nhất 6 ký tự.' },
                  ]}
                  className="form-item"
                >
                  <Input.Password placeholder="Nhập mật khẩu" />
                </Form.Item>
              </Col>

              <Col xs={24} sm={12}>
                <Form.Item
                  label="Nhập lại mật khẩu"
                  name="confirmPassword"
                  dependencies={['password']}
                  rules={[
                    { required: true, message: 'Vui lòng xác nhận mật khẩu!' },
                    ({ getFieldValue }) => ({
                      validator(_, value) {
                        if (!value || getFieldValue('password') === value) {
                          return Promise.resolve();
                        }
                        return Promise.reject(
                          new Error('Mật khẩu không khớp!')
                        );
                      },
                    }),
                  ]}
                  className="form-item"
                >
                  <Input.Password placeholder="Nhập lại mật khẩu" />
                </Form.Item>
              </Col>

              {/* <Col xs={24}>
                <Form.Item
                  label="Ảnh đại diện"
                  name="imageUrl"
                  valuePropName="fileList"
                  getValueFromEvent={(e) => {
                    if (Array.isArray(e)) return e;
                    return e?.fileList;
                  }}
                  className="form-item"
                >
                  <Upload
                    beforeUpload={() => false} // Không upload tự động
                    accept="image/*"
                    listType="picture"
                    maxCount={1}
                    showUploadList={true}
                  >
                    <Button icon={<UploadOutlined />}>Chọn ảnh</Button>
                  </Upload>
                </Form.Item>
              </Col> */}

              <Col xs={24}>
                <Form.Item
                  name="agreement"
                  valuePropName="checked"
                  rules={[
                    {
                      validator: (_, value) =>
                        value
                          ? Promise.resolve()
                          : Promise.reject(
                              new Error('Bạn cần chấp nhận điều khoản')
                            ),
                    },
                  ]}
                  className="agreement-item"
                >
                  <Checkbox>
                    Tôi đồng ý với <Link>điều khoản</Link> và{' '}
                    <Link>chính sách bảo mật</Link>
                  </Checkbox>
                </Form.Item>
              </Col>

              <Col xs={24}>
                <Form.Item className="submit-item">
                  <Button
                    type="primary"
                    htmlType="submit"
                    size={isSmallScreen ? 'middle' : 'large'}
                    loading={loading}
                    block
                    className="submit-btn"
                  >
                    Đăng ký
                  </Button>
                </Form.Item>
              </Col>
            </Row>
          </Form>
        </div>
      </div>
    </div>
  );
};
