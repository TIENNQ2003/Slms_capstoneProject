import { Modal, Form, Input, Select, Button, Row, Col, message } from 'antd';
import { useEffect } from 'react';

import {
  ObjectPlatform,
  ObjectType,
} from '../../types/object/enum/ObjectPlatform';
import axiosInstance from '../../configs/AxiosConfig';

// Enums

export const ObjectPlatformLabelMap = {
  [ObjectPlatform.Facebook]: 'Facebook',
  [ObjectPlatform.Tiktok]: 'Tiktok',
  [ObjectPlatform.Youtube]: 'Youtube',
  [ObjectPlatform.Website]: 'Website',
};

export const ObjectTypeLabelMap = {
  [ObjectType.User]: 'Người dùng',
  [ObjectType.Page]: 'Trang',
  [ObjectType.Group]: 'Nhóm',
};

const platformOptions = Object.entries(ObjectPlatformLabelMap).map(
  ([key, label]) => ({
    label,
    value: Number(key),
  })
);

const typeOptions = Object.entries(ObjectTypeLabelMap).map(([key, label]) => ({
  label,
  value: key,
}));

interface EditObjectFormProps {
  visible: boolean;
  onCancel: () => void;
  record: any;
  onUpdated: () => void;
}

const EditObjectForm: React.FC<EditObjectFormProps> = ({
  visible,
  onCancel,
  record,
  onUpdated,
}) => {
  const [form] = Form.useForm();

  useEffect(() => {
    if (record) {
      form.setFieldsValue({
        name: record.name,
        url: record.url,
        objectPlatform: record.objectPlatform,
        type: record.type,
        // isActive: record.isActive,
      });
    }
  }, [record, form]);

  const handleSave = async () => {
    try {
      const values = await form.validateFields();
      const payload = {
        id: record.id,
        ...values,
        createdDate: record.createdDate,
        isActive: true,
      };

      const response = await axiosInstance.put(
        `/Objects/UpdateObject/${record.id}`,
        payload
      );

      if (response.data.statusCode === '422') {
        message.error('Tên hoặc url đã tồn tại trong hệ thống');
        return;
      }

      if (response.data?.statusCode === '400') {
        message.error('Đường dẫn URL không hợp lệ');
        return;
      }
      
      if (response.data.statusCode == '200') {
        message.success('Cập nhật nguồn thu thập thành công');
      }

      onUpdated();
      onCancel();
    } catch (error) {
      message.error('Đã xảy ra lỗi khi cập nhật nguồn thu thập');
      throw error;
    }
  };

  return (
    <Modal
      title="Cập nhật nguồn thu thập"
      open={visible}
      onCancel={onCancel}
      footer={null}
      width={800}
    >
      <Form form={form} layout="vertical">
        <Row gutter={16}>
          <Col span={12}>
            <Form.Item
              label="Tên đối tượng"
              name="name"
              rules={[
                { required: true, message: 'Vui lòng nhập tên đối tượng' },
              ]}
            >
              <Input placeholder="Tên đối tượng" />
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
              <Input placeholder="URL đối tượng" />
            </Form.Item>
          </Col>
        </Row>

        <Row gutter={16}>
          <Col span={12}>
            <Form.Item
              label="Nguồn dữ liệu"
              name="objectPlatform"
              rules={[
                { required: true, message: 'Vui lòng chọn nguồn dữ liệu' },
              ]}
            >
              <Select options={platformOptions} placeholder="Chọn nền tảng" />
            </Form.Item>
          </Col>
          <Col span={12}>
            <Form.Item
              label="Loại đối tượng"
              name="type"
              rules={[
                { required: true, message: 'Vui lòng chọn loại đối tượng' },
              ]}
            >
              <Select options={typeOptions} placeholder="Chọn loại" />
            </Form.Item>
          </Col>
        </Row>

        <div
          style={{ display: 'flex', justifyContent: 'flex-end', gap: '8px' }}
        >
          <Button onClick={onCancel}>Hủy</Button>
          <Button type="primary" onClick={handleSave}>
            Lưu
          </Button>
        </div>
      </Form>
    </Modal>
  );
};

export default EditObjectForm;
