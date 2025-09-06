import {
  Button,
  Checkbox,
  Col,
  Flex,
  Form,
  Input,
  Row,
  Spin,
  Typography,
} from 'antd';
import { useMediaQuery } from 'react-responsive';
import { useEffect, useRef } from 'react';
import './VideoBackground.css';
import { useSignIn } from '../../hooks/Auth/useSignIn';
import { PATH_DASHBOARD, PATH_MANAGEMENT } from '../../constants/routes';
import { useNavigate, useLocation } from 'react-router-dom';
import { VideoBackground } from './VideoBackground';

const { Title, Link } = Typography;

type FieldType = {
  email?: string;
  password?: string;
  remember?: boolean;
};

export const SignInPage = () => {
  const isMobile = useMediaQuery({ maxWidth: 769 });

  const navigate = useNavigate();

  const location = useLocation();

  const videoRef = useRef<HTMLVideoElement>(null);

  const { signIn, loading } = useSignIn();

  useEffect(() => {
    const token = localStorage.getItem('accessToken');
    const isAdmin = localStorage.getItem('isAdmin');

    if (token) {
      if (isAdmin === '1') {
        navigate(PATH_MANAGEMENT.users);
      } else {
        navigate(PATH_DASHBOARD.default);
      }
    }
  }, []);

  useEffect(() => {
    const video = videoRef.current;
    if (!video) return;

    const handleLoadedData = () => {
      let attempts = 0;
      const maxAttempts = 3;

      const tryPlay = () => {
        video
          .play()
          .then(() => console.log('Video played successfully'))
          .catch((error) => {
            attempts++;
            if (attempts < maxAttempts) {
              setTimeout(tryPlay, 200);
            } else {
              console.error('Video autoplay failed after retries:', error);
            }
          });
      };

      tryPlay();
    };

    video.addEventListener('loadeddata', handleLoadedData);
    return () => {
      video.removeEventListener('loadeddata', handleLoadedData);
    };
  }, []);

  const onFinish = async (values: FieldType) => {
    if (values.email && values.password) {
      await signIn(values.email, values.password);
      const token = localStorage.getItem('accessToken');
      if (token) {
        const redirectPath =
          location.state?.from?.pathname ||
          (localStorage.getItem('isAdmin') === '1'
            ? PATH_MANAGEMENT.users
            : PATH_DASHBOARD.default);

        navigate(redirectPath, { replace: true });
      }
    }
  };

  return (
    <Row
      style={{
        height: '100vh',
        width: '100%',
        position: 'relative',
        justifyContent: 'center',
        overflow: 'hidden',
        alignItems: 'center',
      }}
    >
      {/* <video
        ref={videoRef}
        autoPlay
        loop
        muted
        playsInline
        preload="auto"
        style={{
          position: 'fixed',
          top: 0,
          left: 0,
          width: '100%',
          height: '100%',
          objectFit: 'cover',
          zIndex: 0,
        }}
      >
        <source src={backgroundVideo} type="video/mp4" />
      </video> */}
      <VideoBackground />
      <Col
        xs={24}
        sm={20}
        md={12}
        lg={8}
        style={{
          backgroundColor: 'rgba(255, 255, 255, 0.85)',
          padding: '2rem',
          borderRadius: '12px',
          boxShadow: '0 8px 24px rgba(0, 0, 0, 0.2)',
          zIndex: 1,
        }}
      >
        <Spin spinning={loading}>
          <Flex
            vertical
            align={isMobile ? 'center' : 'flex-start'}
            justify="center"
            gap="middle"
            style={{ height: '100%', padding: '2rem' }}
          >
            <Title className="m-0">Đăng nhập</Title>

            <Form
              name="sign-in-form"
              layout="vertical"
              labelCol={{ span: 24 }}
              wrapperCol={{ span: 24 }}
              initialValues={{
                email: '',
                password: '',
                remember: true,
              }}
              onFinish={onFinish}
              autoComplete="off"
              requiredMark={false}
            >
              <Row gutter={[8, 0]}>
                <Col xs={24}>
                  <Form.Item<FieldType>
                    label="Email"
                    name="email"
                    rules={[
                      {
                        required: true,
                        message: 'Vui lòng nhập email',
                      },
                    ]}
                  >
                    <Input type="email" />
                  </Form.Item>
                </Col>
                <Col xs={24}>
                  <Form.Item<FieldType>
                    label="Mật khẩu"
                    name="password"
                    rules={[
                      { required: true, message: 'Vui lòng nhập mật khẩu' },
                    ]}
                  >
                    <Input.Password />
                  </Form.Item>
                </Col>
                <Col xs={24}>
                  <Form.Item<FieldType> name="remember" valuePropName="checked">
                    <Checkbox>Ghi nhớ tôi</Checkbox>
                  </Form.Item>
                </Col>
              </Row>
              <Form.Item>
                <Flex align="center" justify="space-between">
                  <Button type="primary" htmlType="submit">
                    Đăng nhập
                  </Button>

                  <Link
                    onClick={() => navigate('/auth/password-reset')}
                    style={{ marginLeft: '8px' }}
                  >
                    Quên mật khẩu
                  </Link>
                </Flex>
              </Form.Item>
            </Form>
          </Flex>
        </Spin>
      </Col>
    </Row>
  );
};
