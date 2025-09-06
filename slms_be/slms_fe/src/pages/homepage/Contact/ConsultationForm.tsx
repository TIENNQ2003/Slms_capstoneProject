import React from 'react';
import {
  Button,
  Col,
  Form,
  Input,
  message,
  Row,
  Select,
  Typography,
} from 'antd';
import { MailOutlined, PhoneOutlined, HomeOutlined } from '@ant-design/icons';
import { HeaderBar } from '../HeaderBar';
import CustomFormItem from './CustomFormItem';
import { useNavigate } from 'react-router-dom';
import { ICreateConsultation } from '../../../types/consultation/interface/consultation.interface';
import axiosInstance from '../../../configs/AxiosConfig';

const { Title, Paragraph } = Typography;
const { TextArea } = Input;

export const ConsultationForm: React.FC = () => {
  const navigate = useNavigate();

  const handleSubmit = async (values: ICreateConsultation) => {
    try {
      const payload: ICreateConsultation = {
        fullName: values.fullName,
        email: values.email,
        detailDemand: values.detailDemand,
        company: values.company,
        position: values.company,
        phoneNumber: values.phoneNumber,
      };

      const response = await axiosInstance.post(
        '/Consultation/consultation',
        payload
      );

      if (response.data?.statusCode === '200') {
        navigate('/send-form-success');
      } else {
        message.error('Đăng ký không thành công. Vui lòng thử lại.');
      }
    } catch (error) {
      console.error(error);
      message.error('Đã xảy ra lỗi khi gửi thông tin.');
    }
  };

  return (
    <div style={{ backgroundColor: '#fff' }}>
      {/* Header Section */}

      <HeaderBar />

      <div
        style={{
          backgroundColor: '#166fe5',
          padding: '40px 0',
          marginLeft: '50px',
          marginRight: '50px',
          textAlign: 'center',
          height: 300,
        }}
      >
        <Title
          style={{
            color: '#fff',
            marginTop: 60,
            fontSize: 41,
            fontWeight: 'bold',
          }}
          level={2}
        >
          ĐĂNG KÝ TƯ VẤN DỊCH VỤ
        </Title>
      </div>

      {/* Main Content */}
      <div style={{ padding: '40px 10%', backgroundColor: '#fff' }}>
        <Row gutter={[32, 32]}>
          {/* LEFT: Form */}
          <Col xs={24} md={16}>
            <Title
              level={3}
              style={{
                color: '#0026ff',
                marginLeft: 190,
                fontSize: 34,
                fontWeight: 700,
              }}
            >
              FORM ĐĂNG KÝ TƯ VẤN
            </Title>
            <Paragraph>
              (<b>*</b>)Lưu ý: Form đăng ký này xin phép chỉ dành cho Doanh
              nghiệp cần tư vấn dịch vụ và giải pháp Social Listening
            </Paragraph>

            <div
              style={{
                border: '3px dotted #166fe5',
                borderRadius: 10,
                padding: 24,
              }}
            >
              <Form layout="vertical" onFinish={handleSubmit}>
                <Row gutter={16}>
                  <Col span={12}>
                    <CustomFormItem label="Họ và tên:" name="fullName" required>
                      <Input />
                    </CustomFormItem>
                  </Col>
                  <Col span={12}>
                    <CustomFormItem
                      label="Email công việc:"
                      name="email"
                      required
                    >
                      <Input />
                    </CustomFormItem>
                  </Col>

                  <Col span={12}>
                    <CustomFormItem
                      label="Số điện thoại:"
                      name="phoneNumber"
                      required
                    >
                      <Input />
                    </CustomFormItem>
                  </Col>
                  <Col span={12}>
                    <CustomFormItem label="Chức danh:" name="position" required>
                      <Input />
                    </CustomFormItem>
                  </Col>

                  <Col span={12}>
                    <CustomFormItem label="Công ty:" name="company" required>
                      <Input />
                    </CustomFormItem>
                  </Col>
                  <Col span={12}>
                    <CustomFormItem label="Ngành hàng:" required>
                      <Input />
                    </CustomFormItem>
                  </Col>

                  <Col span={24}>
                    <CustomFormItem
                      label="Nhu cầu cụ thể:"
                      name="detailDemand"
                      required
                    >
                      <TextArea rows={4} />
                    </CustomFormItem>
                  </Col>

                  <Col span={24}>
                    <CustomFormItem label="Bạn đã từng sử dụng dịch vụ nào ở trên chưa?">
                      <Select defaultValue="Chưa bao giờ">
                        <Select.Option value="Chưa bao giờ">
                          Chưa bao giờ
                        </Select.Option>
                        <Select.Option value="Đã từng sử dụng">
                          Đã từng sử dụng
                        </Select.Option>
                      </Select>
                    </CustomFormItem>
                  </Col>

                  <Col span={24}>
                    <CustomFormItem label="Điểm khiến bạn Chưa Hài Lòng khi sử dụng các dịch vụ trước đây?">
                      <TextArea />
                    </CustomFormItem>
                  </Col>

                  <Col span={24}>
                    <Button
                      type="primary"
                      htmlType="submit"
                      size="large"
                      style={{
                        backgroundColor: '#166fe5',
                        borderColor: '#166fe5',
                      }}
                    >
                      Gửi thông tin
                    </Button>
                  </Col>
                </Row>
              </Form>
            </div>
          </Col>

          {/* RIGHT: Contact info */}
          <Col xs={24} md={8}>
            <Title level={4} style={{ color: '#0026ff' }}>
              <HomeOutlined /> Địa chỉ:
            </Title>
            <Paragraph style={{ fontSize: 24 }}>
              <b>Khu CNC Hòa Lạc, Thạch Thất, Hà Nội</b>
            </Paragraph>
            <hr />
            <Title level={4} style={{ color: '#0026ff' }}>
              <PhoneOutlined /> Điện thoại:
            </Title>
            <Paragraph style={{ fontSize: 24 }}>
              <b>0964.899.003</b>
            </Paragraph>
            <hr />
            <Title level={4} style={{ color: '#0026ff' }}>
              <MailOutlined /> Email:
            </Title>
            <Paragraph style={{ fontSize: 24 }}>
              <b>slms2025@gmail.com</b>
            </Paragraph>
          </Col>
        </Row>
      </div>
    </div>
  );
};
