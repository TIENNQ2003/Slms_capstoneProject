import React, { useState, useEffect, useCallback } from 'react';
import {
  Button,
  Flex,
  Modal,
  Form,
  Input,
  Space,
  Radio,
  TimePicker,
  message,
  DatePicker,
  Switch, // thêm Switch
} from 'antd';
import dayjs from 'dayjs';
import axiosInstance from '../../configs/AxiosConfig';
import { PlatformDropdown } from './PlatformDropdown';
import { TopicDataType } from '../../pages/topic-management.tsx';
import './TopicDetail.css';

type SelectedObjectsType = Record<string, ObjectShortViewModel[]>;

interface ObjectShortViewModel {
  id: string;
  name: string;
  objectPlatform: number;
}

interface TopicDetailProps {
  open: boolean;
  onClose: () => void;
  initialData: TopicDataType & { objects?: ObjectShortViewModel[] };
}

export const TopicDetail: React.FC<TopicDetailProps> = ({
  open,
  onClose,
  initialData,
}) => {
  const [form] = Form.useForm();
  const [keywords] = useState<string[]>(
    initialData?.keywordsList.map((item) => item.keyword) || ['']
  );
  const [selectedObjects, setSelectedObjects] = useState<SelectedObjectsType>(
    () => {
      const result: SelectedObjectsType = {
        tiktok: [],
        youtube: [],
        facebook: [],
        google: [],
      };
      if (initialData?.objects && Array.isArray(initialData.objects)) {
        initialData.objects.forEach((obj) => {
          switch (obj.objectPlatform) {
            case 0:
              result.facebook.push(obj);
              break;
            case 1:
              result.tiktok.push(obj);
              break;
            case 2:
              result.youtube.push(obj);
              break;
            case 3:
              result.google.push(obj);
              break;
          }
        });
      }
      return result;
    }
  );
  const [crawlTimes] = useState<dayjs.Dayjs[]>(
    initialData?.settingsList.map((s) => dayjs(s.crawlTime, 'HH:mm:ss')) || [
      dayjs(),
    ]
  );

  const crawlDateFrom = (initialData as any).crawlDateFrom;
  const searchTypeInt =
    typeof initialData.searchType === 'number' ? initialData.searchType : 0;

  useEffect(() => {
    if (initialData) {
      form.setFieldsValue({
        topicName: initialData.name,
      });
    }
  }, [initialData, form]);

  const handleObjectChange = (
    platform: string,
    value: ObjectShortViewModel[]
  ) => {
    setSelectedObjects({
      ...selectedObjects,
      [platform]: value,
    });
  };

  const renderSelectedTags = (platform: string) => {
    const objects = selectedObjects[platform] || [];
    if (objects.length === 0) return '';
    if (objects.length <= 2) return objects.map((o) => o.name).join(', ');
    return `${objects[0].name}, ${objects[1].name} +${
      objects.length - 2
    } nguồn khác`;
  };

  const getFullSelectedTags = (platform: string) => {
    const objects = selectedObjects[platform] || [];
    return objects.map((o) => o.name).join(', ');
  };

  return (
    <Modal
      title="Chi tiết chuyên đề"
      open={open}
      onCancel={onClose}
      footer={[
        <Button key="close" onClick={onClose}>
          Đóng
        </Button>,
      ]}
      width={800}
    >
      <div style={{ maxHeight: '600px', overflowY: 'auto' }}>
        <Form
          form={form}
          layout="horizontal"
          labelCol={{ span: 6, style: { minWidth: '150px' } }}
          wrapperCol={{ span: 18 }}
        >
          <Form.Item label="Tên chuyên đề" name="topicName">
            <Input
              placeholder="Tên chuyên đề"
              style={{
                width: '60%',
                background: '#fff',
                color: '#222',
                fontWeight: 500,
                opacity: 1,
                WebkitTextFillColor: '#222',
              }}
              disabled
            />
          </Form.Item>

          <Form.Item label="Từ khóa">
            {keywords.map((keyword, index) => (
              <Space
                key={index}
                style={{ display: 'flex', marginBottom: 8 }}
                align="baseline"
              >
                <Input
                  style={{
                    width: '100%',
                    background: '#fff',
                    color: '#222',
                    fontWeight: 500,
                    opacity: 1,
                    WebkitTextFillColor: '#222',
                  }}
                  value={keyword}
                  disabled
                />
              </Space>
            ))}
          </Form.Item>

          <Form.Item label="Nguồn thu thập dữ liệu">
            <Radio.Group value={searchTypeInt} disabled>
              <Radio
                value={0}
                style={{
                  background: '#fff',
                  color: '#222',
                  fontWeight: 500,
                  opacity: 1,
                }}
              >
                Tất cả các nguồn
              </Radio>
              <Radio
                value={1}
                style={{
                  background: '#fff',
                  color: '#222',
                  fontWeight: 500,
                  opacity: 1,
                }}
              >
                Nguồn cụ thể
              </Radio>
            </Radio.Group>
          </Form.Item>

          {searchTypeInt > 0 && (
            <>
              <PlatformDropdown
                platform="tiktok"
                selectedObjects={selectedObjects.tiktok}
                handleObjectChange={handleObjectChange}
                isViewMode={true}
                renderSelectedTags={renderSelectedTags}
                getFullSelectedTags={getFullSelectedTags}
              />
              <PlatformDropdown
                platform="youtube"
                selectedObjects={selectedObjects.youtube}
                handleObjectChange={handleObjectChange}
                isViewMode={true}
                renderSelectedTags={renderSelectedTags}
                getFullSelectedTags={getFullSelectedTags}
              />
              <PlatformDropdown
                platform="facebook"
                selectedObjects={selectedObjects.facebook}
                handleObjectChange={handleObjectChange}
                isViewMode={true}
                renderSelectedTags={renderSelectedTags}
                getFullSelectedTags={getFullSelectedTags}
              />
              <PlatformDropdown
                platform="google"
                selectedObjects={selectedObjects.google}
                handleObjectChange={handleObjectChange}
                isViewMode={true}
                renderSelectedTags={renderSelectedTags}
                getFullSelectedTags={getFullSelectedTags}
              />
            </>
          )}

          <Form.Item label="Thời gian thu thập">
            <Flex wrap="wrap" gap={8}>
              {crawlTimes.map((time, index) => (
                <Space
                  key={index}
                  align="center"
                  style={{
                    marginBottom: 8,
                    background: 'aliceblue',
                    padding: '6px 12px',
                    borderRadius: 8,
                    marginRight: 8,
                  }}
                >
                  <TimePicker
                    value={time}
                    format="HH:mm"
                    style={{
                      width: '90px',
                      background: '#fff',
                      color: '#222',
                      fontWeight: 500,
                      opacity: 1,
                    }}
                    disabled
                    minuteStep={30}
                    allowClear={false}
                    inputReadOnly={true}
                    className="topic-detail-picker"
                  />
                </Space>
              ))}
            </Flex>
          </Form.Item>

          <Form.Item label="Thu thập dữ liệu từ ngày">
            {typeof crawlDateFrom === 'string' && crawlDateFrom ? (
              <DatePicker
                value={dayjs(crawlDateFrom)}
                format="YYYY-MM-DD"
                style={{
                  width: '60%',
                  background: '#fff',
                  color: '#222',
                  fontWeight: 500,
                  opacity: 1,
                }}
                disabled
                inputReadOnly={true}
                className="topic-detail-picker"
              />
            ) : (
              <Input
                value="Không có dữ liệu"
                disabled
                style={{
                  width: '60%',
                  background: '#fff',
                  color: '#222',
                  fontWeight: 500,
                  opacity: 1,
                }}
              />
            )}
          </Form.Item>

          <Form.Item label="Tự động thu thập">
            <Switch
              checked={(initialData as any)?.isAutoCrawler ?? false}
              disabled
              className="topic-detail-switch"
            />
          </Form.Item>
        </Form>
      </div>
    </Modal>
  );
};

export default TopicDetail;
