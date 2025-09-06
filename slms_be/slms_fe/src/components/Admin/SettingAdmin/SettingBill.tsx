import React, { useEffect, useState } from 'react';
import {
  Button,
  Card,
  Col,
  Form,
  InputNumber,
  Row,
  Space,
  Tooltip,
  message,
} from 'antd';
import { PlusOutlined, SaveOutlined } from '@ant-design/icons';
import axios from 'axios';
import axiosInstance from '../../../configs/AxiosConfig';

interface RechargePackage {
  id: string;
  name: string;
  price: number;
  plus: number;
}

const SettingBill: React.FC = () => {
  const [form] = Form.useForm();
  const [packages, setPackages] = useState<RechargePackage[]>([]);
  const [showPlusFields, setShowPlusFields] = useState<Record<string, boolean>>(
    {}
  );

  const fetchPackages = async () => {
    try {
      const res = await axiosInstance.get(
        '/admin/AdminSetting/recharge-packages'
      );
      if (res.data.statusCode === '200') {
        setPackages(res.data.data);
        // init plus fields
        const plusToggle: Record<string, boolean> = {};
        res.data.data.forEach((pkg: RechargePackage) => {
          plusToggle[pkg.id] = pkg.plus > 0;
        });
        setShowPlusFields(plusToggle);
        form.setFieldsValue({ packages: res.data.data });
      }
    } catch (error) {
      console.error(error);
      message.error('Tải dữ liệu thất bại');
    }
  };

  useEffect(() => {
    fetchPackages();
  }, []);

  const handleTogglePlus = (id: string) => {
    setShowPlusFields((prev) => ({
      ...prev,
      [id]: !prev[id],
    }));
  };

  const onFinish = async (values: any) => {
    const payload = {
      packages: values.packages.map((pkg: any) => ({
        name: pkg.name,
        price: pkg.price,
        plus: pkg.plus || 0,
      })),
    };

    try {
      const res = await axiosInstance.put(
        '/admin/AdminSetting/recharge-packages',
        payload
      );
      if (res.data.statusCode === '200') {
        message.success('Cập nhật thành công');
        fetchPackages(); // reload lại
      } else {
        message.error('Cập nhật thất bại');
      }
    } catch (error) {
      console.error(error);
      message.error('Lỗi cập nhật');
    }
  };

  return (
    <Form form={form} onFinish={onFinish} layout="vertical">
      <Row gutter={[16, 16]}>
        <Form.List name="packages">
          {(fields) =>
            fields.map((field, index) => {
              const pkg = packages[index];
              return (
                <Col xs={24} md={12} lg={8} key={pkg?.id || index}>
                  <Card
                    title={pkg?.name}
                    extra={
                      <Tooltip title="Thêm khuyến mãi cộng thêm">
                        <Button
                          type={
                            showPlusFields[pkg.id] || pkg.plus > 0
                              ? 'default'
                              : 'dashed'
                          }
                          icon={<PlusOutlined />}
                          onClick={() => handleTogglePlus(pkg.id)}
                        />
                      </Tooltip>
                    }
                    bordered
                  >
                    <Form.Item
                      name={[field.name, 'name']}
                      label="Tên gói"
                      initialValue={pkg?.name}
                      rules={[{ required: true }]}
                    >
                      <InputNumber style={{ width: '100%' }} disabled />
                    </Form.Item>
                    <Form.Item
                      name={[field.name, 'price']}
                      label="Giá tiền (VNĐ)"
                      initialValue={pkg?.price}
                      rules={[
                        { required: true },
                        {
                          type: 'number',
                          min: 2000,
                          message: 'Tối đa 2.000 VNĐ',
                        },
                      ]}
                    >
                      <InputNumber
                        style={{ width: '100%' }}
                        min={0}
                        formatter={(value) => `${value} VNĐ`}
                        parser={(value) =>
                          parseInt(value?.replace(/[^\d]/g, '') || '0')
                        }
                      />
                    </Form.Item>
                    {(showPlusFields[pkg.id] || pkg.plus > 0) && (
                      <Form.Item
                        name={[field.name, 'plus']}
                        label="Khuyến mãi cộng thêm (VNĐ)"
                        initialValue={pkg?.plus || 0}
                        rules={[
                          {
                            type: 'number',
                            min: 0,
                            message: 'Tối thiểu 0 VNĐ',
                          },
                        ]}
                      >
                        <InputNumber
                          style={{ width: '100%' }}
                          min={0}
                          placeholder="Ví dụ: 20000"
                          formatter={(value) => `${value} VNĐ`}
                          parser={(value) =>
                            parseInt(value?.replace(/[^\d]/g, '') || '0')
                          }
                        />
                      </Form.Item>
                    )}
                  </Card>
                </Col>
              );
            })
          }
        </Form.List>
      </Row>

      <Space style={{ marginTop: 24 }}>
        <Button type="primary" htmlType="submit" icon={<SaveOutlined />}>
          Lưu thay đổi
        </Button>
      </Space>
    </Form>
  );
};

export default SettingBill;
