import { Modal, Form, Input, Button, Row, Col, message, Select } from 'antd';
import { useState } from 'react';
import axiosInstance from '../../configs/AxiosConfig';
import { CreateObject } from '../../types/object/model/object';
import {
  ObjectPlatform,
  ObjectType,
} from '../../types/object/enum/ObjectPlatform';

const sourceOptions = Object.keys(ObjectPlatform)
  .filter((key) => !isNaN(Number(key)))
  .map((key) => ({
    label: ObjectPlatform[Number(key)],
    value: Number(key),
  }));

const typeOptions = Object.entries(ObjectType).map(([key, value]) => ({
  label: value,
  value: key,
}));

const AddObjectForm = ({
  visible,
  onCancel,
  onSave,
  onSaveAndContinue,
  onSuccess,
}) => {
  const [form] = Form.useForm();
  const [loading, setLoading] = useState(false);

  const handleCreate = async (values: CreateObject) => {
    setLoading(true);

    try {
      const payload = {
        name: values.name,
        url: values.url,
        objectPlatform: Number(values.objectPlatform),
        type: values.type,
      };

      const response = await axiosInstance.post(
        '/Objects/CreateObject',
        payload
      );

      if (response.data?.statusCode === '422') {
        message.error('Tên hoặc url đã tồn tại trong hệ thống');
        return;
      }

      if (response.data?.statusCode === '400') {
        message.error('Đường dẫn URL không hợp lệ');
        return;
      }

      form.resetFields();
      message.success('Tạo nguồn thu thập thành công');

      onSuccess();
    } catch (error) {
      message.error('Đã xảy ra lỗi khi tạo nguồn thu thập');
    } finally {
      setLoading(false);
    }
  };

  const handleCancel = () => {
    form.resetFields();
    onCancel();
  };

  return (
    <Modal
      title="Thêm mới nguồn thu thập"
      open={visible}
      footer={null}
      onCancel={handleCancel}
      width={800}
    >
      <Form form={form} layout="vertical" onFinish={handleCreate}>
        <Row gutter={16}>
          <Col span={12}>
            <Form.Item
              label="Tên đối tượng"
              name="name"
              rules={[
                { required: true, message: 'Vui lòng nhập tên đối tượng' },
              ]}
            >
              <Input placeholder="Tên đối tượng." />
            </Form.Item>
          </Col>
          <Col span={12}>
            <Form.Item
              label="URL đối tượng"
              name="url"
              rules={[
                { required: true, message: 'Vui lòng nhập URL đối tượng' },
              ]}
            >
              <Input placeholder="URL đối tượng." />
            </Form.Item>
          </Col>
        </Row>

        <Row gutter={16}>
          <Col span={12}>
            <Form.Item
              label="Chọn nguồn dữ liệu"
              name="objectPlatform"
              rules={[
                { required: true, message: 'Vui lòng chọn nền tảng nguồn dữ liệu' },
              ]}
            >
              <Select placeholder="Chọn loại">
                {sourceOptions.map((option) => (
                  <Select.Option key={option.value} value={option.value}>
                    {option.label}
                  </Select.Option>
                ))}
              </Select>
            </Form.Item>
          </Col>
          <Col span={12}>
            <Form.Item
              label="Chọn loại nguồn dữ liệu"
              name="type"
              rules={[
                { required: true, message: 'Vui lòng chọn loại nguồn dữ liệu' },
              ]}
            >
              <Select placeholder="Chọn loại">
                {typeOptions.map((option) => (
                  <Select.Option key={option.value} value={option.value}>
                    {option.label}
                  </Select.Option>
                ))}
              </Select>
            </Form.Item>
          </Col>
        </Row>

        <div
          style={{ display: 'flex', justifyContent: 'flex-end', gap: '8px' }}
        >
          <Button onClick={onCancel}>Hủy</Button>

          <Button type="primary" htmlType="submit" loading={loading}>
            Lưu
          </Button>
        </div>
      </Form>
    </Modal>
  );
};

export default AddObjectForm;
