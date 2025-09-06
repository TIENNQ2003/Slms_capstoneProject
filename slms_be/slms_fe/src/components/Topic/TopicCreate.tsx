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
  Switch,
} from 'antd';
import { MinusCircleOutlined, PlusOutlined } from '@ant-design/icons';
import dayjs from 'dayjs';
import axiosInstance from '../../configs/AxiosConfig';
import { PlatformDropdown } from './PlatformDropdown';

interface ObjectShortViewModel {
  id: string;
  name: string;
  objectPlatform: number;
}

type SelectedObjectsType = Record<string, ObjectShortViewModel[]>;

interface TopicCreateProps {
  open: boolean;
  onClose: () => void;
  onSuccess: () => void;
}

export const TopicCreate: React.FC<TopicCreateProps> = ({
  open,
  onClose,
  onSuccess,
}) => {
  const [form] = Form.useForm();
  const [keywords, setKeywords] = useState<string[]>(['']);
  const [searchType, setSearchType] = useState<0 | 1>(0);
  const [crawlTimes, setCrawlTimes] = useState<dayjs.Dayjs[]>([
    dayjs().minute(30).second(0),
  ]);
  const [crawlDateFrom, setCrawlDateFrom] = useState<dayjs.Dayjs | null>(null);
  const [loading, setLoading] = useState(false);
  const [errorIndexes, setErrorIndexes] = useState<number[]>([]);
  const [isAutoCrawler, setIsAutoCrawler] = useState<boolean>(false);

  const platforms = [
    { key: 'tiktok', label: 'Tiktok' },
    { key: 'youtube', label: 'Youtube' },
    { key: 'facebook', label: 'Facebook' },
    { key: 'google', label: 'Google' },
  ] as const;

  const [platformStates, setPlatformStates] = useState(
    () =>
      Object.fromEntries(
        platforms.map((p) => [p.key, { searchTerm: '', popoverVisible: false }])
      ) as Record<string, { searchTerm: string; popoverVisible: boolean }>
  );

  const [selectedObjects, setSelectedObjects] = useState<SelectedObjectsType>({
    tiktok: [],
    youtube: [],
    facebook: [],
    google: [],
  });

  const [availableObjects, setAvailableObjects] = useState<
    Record<string, Array<{ label: string; value: string }>>
  >({ tiktok: [], youtube: [], facebook: [], google: [] });

  const [allAvailableObjects, setAllAvailableObjects] = useState<
    Array<{
      id: string;
      name: string;
      platform: string;
      objectPlatform: number;
    }>
  >([]);
  const [isLoadingObjects, setIsLoadingObjects] = useState(false);

  const fetchObjects = useCallback(async () => {
    setIsLoadingObjects(true);
    try {
      const response = await axiosInstance.get('/Objects/Listing');
      const data = response.data;
      setAllAvailableObjects(data.items);
      const newAvailable: Record<
        string,
        Array<{ label: string; value: string }>
      > = {
        tiktok: [],
        youtube: [],
        facebook: [],
        google: [],
      };
      data.items.forEach((obj: any) => {
        if (obj.objectPlatform === 1)
          newAvailable.tiktok.push({ label: obj.name, value: obj.id });
        if (obj.objectPlatform === 2)
          newAvailable.youtube.push({ label: obj.name, value: obj.id });
        if (obj.objectPlatform === 0)
          newAvailable.facebook.push({ label: obj.name, value: obj.id });
        if (obj.objectPlatform === 3)
          newAvailable.google.push({ label: obj.name, value: obj.id });
      });
      setAvailableObjects(newAvailable);
    } catch (error) {
      console.error('Error fetching objects:', error);
      message.error('Đã xảy ra lỗi khi lấy đối tượng');
    } finally {
      setIsLoadingObjects(false);
    }
  }, []);

  useEffect(() => {
    if (open && searchType === 1 && allAvailableObjects.length === 0) {
      fetchObjects();
    }
  }, [open, searchType, allAvailableObjects.length, fetchObjects]);

  useEffect(() => {
    if (open) {
      form.setFieldsValue({ isAutoCrawler: false });
      setIsAutoCrawler(false);
    }
  }, [open, form]);

  const handleOk = async () => {
    const emptyIndex = keywords.findIndex((k) => k.trim() === '');
    if (emptyIndex !== -1) {
      setErrorIndexes([emptyIndex]);
      message.error('Vui lòng nhập đầy đủ từ khóa');
      return;
    }
    const lowerKeywords = keywords.map((k) => k.trim().toLowerCase());
    const duplicateIndexes = lowerKeywords
      .map((k, i) => (lowerKeywords.indexOf(k) !== i ? i : -1))
      .filter((i) => i !== -1);
    if (duplicateIndexes.length > 0) {
      setErrorIndexes(duplicateIndexes);
      message.error('Không được nhập từ khóa trùng nhau');
      return;
    }
    setErrorIndexes([]);
    if (searchType === 1) {
      const totalSelected =
        selectedObjects.tiktok.length +
        selectedObjects.youtube.length +
        selectedObjects.facebook.length +
        selectedObjects.google.length;
      if (totalSelected === 0) {
        message.error('Vui lòng chọn ít nhất một nguồn');
        return;
      }
    }
    try {
      setLoading(true);
      const values = await form.validateFields();
      const timeSet = new Set(crawlTimes.map((t) => t.format('HH:mm')));
      if (timeSet.size !== crawlTimes.length) {
        message.error('Trùng lặp thời gian thu thập');
        setLoading(false);
        return;
      }
      const formattedKeywordsList = keywords.filter((k) => k.trim() !== '');
      if (formattedKeywordsList.length === 0) {
        message.error('Vui lòng nhập ít nhất một từ khóa');
        setLoading(false);
        return;
      }
      const formattedSettingsList = crawlTimes.map((currentTime) => ({
        crawlTime: currentTime.format('HH:mm:ss'),
      }));

      const requestBody = {
        name: values.topicName,
        objectIds: [
          ...selectedObjects.tiktok.map((o) => o.id),
          ...selectedObjects.youtube.map((o) => o.id),
          ...selectedObjects.facebook.map((o) => o.id),
          ...selectedObjects.google.map((o) => o.id),
        ],
        keywordsList: formattedKeywordsList,
        settingsList: formattedSettingsList,
        searchType: searchType,
        crawlDateFrom: crawlDateFrom
          ? crawlDateFrom.format('YYYY-MM-DD')
          : null,
        isAutoCrawler: values.isAutoCrawler,
      };

      const response = await axiosInstance.post(
        '/Topics/CreateTopic',
        requestBody
      );

      if (response.data?.statusCode === '422') {
        message.error('Tên chuyên đề đã tồn tại trong hệ thống');
        setLoading(false);
        return;
      }

      if (response.data?.statusCode === '200') {
        message.success('Tạo chuyên đề thành công');
        resetForm();
        onSuccess();
        onClose();
      } else {
        message.error(response.data?.message || 'Đã xảy ra lỗi khi tạo chuyên đề');
      }
    } catch (errorInfo) {
      message.error('Đã xảy ra lỗi khi tạo chuyên đề');
    } finally {
      setLoading(false);
    }
  };

  const handlePlatformStateChange = (
    platform: string,
    field: 'searchTerm' | 'popoverVisible',
    value: any
  ) => {
    setPlatformStates((prev) => ({
      ...prev,
      [platform]: { ...prev[platform], [field]: value },
    }));
  };

  const handleObjectChange = useCallback(
    (platform: string, value: ObjectShortViewModel[]) => {
      setSelectedObjects((prev) => ({ ...prev, [platform]: value }));
    },
    []
  );

  const renderSelectedTags = (platform: string) => {
    const objects = selectedObjects[platform] || [];
    if (objects.length === 0) return '';
    if (objects.length <= 2) return objects.map((o) => o.name).join(', ');
    return `${objects[0].name}, ${objects[1].name} +${objects.length - 2
      } nguồn khác`;
  };

  const getFullSelectedTags = (platform: string) => {
    const objects = selectedObjects[platform] || [];
    return objects.map((o) => o.name).join(', ');
  };

  const resetForm = () => {
    form.resetFields();
    setKeywords(['']);
    setSelectedObjects({ tiktok: [], youtube: [], facebook: [], google: [] });
    setCrawlTimes([dayjs().minute(30).second(0)]);
    setSearchType(0);
    setPlatformStates(
      Object.fromEntries(
        platforms.map((p) => [p.key, { searchTerm: '', popoverVisible: false }])
      )
    );
    setCrawlDateFrom(null);
    setIsAutoCrawler(false);
    form.setFieldsValue({ isAutoCrawler: false });
  };

  const handleCancel = () => {
    resetForm();
    onClose();
  };

  const addKeyword = () => {
    setKeywords([...keywords, '']);
  };

  const removeKeyword = (index: number) => {
    const newKeywords = [...keywords];
    newKeywords.splice(index, 1);
    setKeywords(newKeywords);
  };

  const handleKeywordChange = (index: number, value: string) => {
    const newKeywords = [...keywords];
    newKeywords[index] = value;
    setKeywords(newKeywords);
  };

  const addCrawlTime = () => {
    const now = dayjs();
    const minute = now.minute();
    const rounded =
      minute < 30
        ? now.minute(30).second(0)
        : now.add(1, 'hour').minute(0).second(0);
    setCrawlTimes([...crawlTimes, rounded]);
  };

  const removeCrawlTime = (index: number) => {
    const newCrawlTimes = [...crawlTimes];
    newCrawlTimes.splice(index, 1);
    setCrawlTimes(newCrawlTimes);
  };

  const handleCrawlTimeChange = (time: dayjs.Dayjs | null, index: number) => {
    if (time) {
      const newCrawlTimes = [...crawlTimes];
      newCrawlTimes[index] = time;
      setCrawlTimes(newCrawlTimes);
    }
  };

  const handleSearchTypeChange = (e: any) => {
    const value = e.target.value;
    setSearchType(value);
    if (value === 0) {
      setSelectedObjects({
        tiktok: [],
        youtube: [],
        facebook: [],
        google: [],
      });
    } else if (value === 1 && allAvailableObjects.length === 0) {
      fetchObjects();
    }
  };

  return (
    <Modal
      title="Thêm mới chuyên đề"
      open={open}
      onOk={handleOk}
      onCancel={handleCancel}
      width={800}
      footer={[
        <Button key="back" onClick={handleCancel}>
          Hủy
        </Button>,
        <Button
          key="submit"
          type="primary"
          onClick={handleOk}
          loading={loading}
        >
          Thêm
        </Button>,
      ]}
    >
      <div style={{ maxHeight: '600px', overflowY: 'auto' }}>
        <Form
          form={form}
          layout="horizontal"
          labelCol={{ span: 6, style: { minWidth: '150px' } }}
          wrapperCol={{ span: 18 }}
        >
          <Form.Item
            label="Tên chuyên đề"
            name="topicName"
            required={true}
            tooltip="Nhập tên gọi để dễ phân biệt và quản lý chuyên đề này."
            rules={[
              { required: true, message: 'Vui lòng nhập tên chuyên đề' },
            ]}
          >
            <Input placeholder="Tên chuyên đề" style={{ width: '60%' }} />
          </Form.Item>

          <Form.Item
            label="Từ khóa"
            required={true}
            tooltip="Từ khóa chính để hệ thống sử dụng khi thu thập nội dung. Bạn có thể nhập 1 hoặc nhiều từ liên quan đến chủ đề."
            name="keywordsList"
            rules={[
              {
                validator: (_, value) => {
                  const valid =
                    keywords.filter((k) => k.trim() !== '').length > 0;
                  return valid
                    ? Promise.resolve()
                    : Promise.reject('Vui lòng nhập ít nhất một từ khóa');
                },
              },
            ]}
          >
            {keywords.map((keyword, index) => (
              <Space
                key={index}
                style={{ display: 'flex', marginBottom: 8 }}
                align="baseline"
              >
                <Input
                  placeholder="Thêm từ khóa"
                  style={{
                    width: '100%',
                    borderColor: errorIndexes.includes(index)
                      ? 'red'
                      : undefined,
                  }}
                  value={keyword}
                  onChange={(e) => handleKeywordChange(index, e.target.value)}
                />
                {keywords.length > 1 && (
                  <MinusCircleOutlined
                    onClick={() => removeKeyword(index)}
                    style={{ color: 'red' }}
                  />
                )}
              </Space>
            ))}
            {keywords.length < 4 && (
              <Button
                type="dashed"
                onClick={addKeyword}
                icon={<PlusOutlined />}
              >
                Thêm từ khóa
              </Button>
            )}
          </Form.Item>

          <Form.Item
            label="Nguồn thu thập dữ liệu"
            required={true}
            rules={[
              {
                validator: (_, value) =>
                  searchType === 0 ||
                    (searchType === 1 &&
                      (selectedObjects.tiktok.length > 0 ||
                        selectedObjects.youtube.length > 0 ||
                        selectedObjects.facebook.length > 0 ||
                        selectedObjects.google.length > 0))
                    ? Promise.resolve()
                    : Promise.reject(
                      'Vui lòng nhập ít nhất một đối tượng hoặc "Tìm kiếm tất cả"'
                    ),
              },
            ]}
          >
            <Radio.Group onChange={handleSearchTypeChange} value={searchType}>
              <Radio value={0}>Tất cả các nguồn</Radio>
              <Radio value={1}>Nguồn cụ thể</Radio>
            </Radio.Group>
          </Form.Item>

          {searchType === 1 && (
            <>
              {platforms.map((p) => (
                <PlatformDropdown
                  key={p.key}
                  platform={p.key}
                  selectedObjects={selectedObjects[p.key]}
                  handleObjectChange={handleObjectChange}
                  isViewMode={false}
                  renderSelectedTags={renderSelectedTags}
                  getFullSelectedTags={getFullSelectedTags}
                />
              ))}
            </>
          )}

          <Form.Item
            label="Thời gian thu thập"
            required={true}
            tooltip="Chọn khung giờ trong ngày mà hệ thống sẽ bắt đầu thu thập dữ liệu."
            rules={[
              {
                validator: (_, value) =>
                  crawlTimes.length > 0
                    ? Promise.resolve()
                    : Promise.reject(
                      'Vui lòng thêm ít nhất một thời gian thu thập'
                    ),
              },
            ]}
          >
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
                    onChange={(newTime) =>
                      handleCrawlTimeChange(newTime, index)
                    }
                    format="HH:mm"
                    style={{ width: '90px' }}
                    minuteStep={30}
                    allowClear={false}
                    inputReadOnly={true}
                  />
                  {crawlTimes.length > 1 && (
                    <MinusCircleOutlined
                      onClick={() => removeCrawlTime(index)}
                      style={{ color: 'red' }}
                    />
                  )}
                </Space>
              ))}
            </Flex>
            {/* <Space align="center" style={{ marginBottom: 8, marginTop: 12 }}>
              <Button
                type="dashed"
                onClick={addCrawlTime}
                icon={<PlusOutlined />}
              >
                Thêm thời gian
              </Button>
            </Space> */}
          </Form.Item>

          <Form.Item
            label="Thu thập dữ liệu từ ngày"
            name="crawlDateFrom"
            required={true}
            tooltip="Ngày bắt đầu thu thập dữ liệu từ các nguồn đã chọn. Các dữ liệu trước ngày này sẽ không được thu thập."
            rules={[
              {
                required: true,
                message: 'Vui lòng nhập ngày bắt đầu thu thập',
              },
            ]}
          >
            <DatePicker
              value={crawlDateFrom}
              onChange={setCrawlDateFrom}
              format="YYYY-MM-DD"
              style={{ width: '60%' }}
              placeholder="Chọn ngày bắt đầu"
            />
          </Form.Item>

          <Form.Item
            label="Tự động thu thập"
            name="isAutoCrawler"
            valuePropName="checked"
            tooltip="Bật công tắc để hệ thống tự động thu thập dữ liệu hàng ngày theo lịch đã thiết lập."
            style={{ marginBottom: 16 }}
          >
            <Switch
              checked={form.getFieldValue('isAutoCrawler')}
              onChange={(val) => {
                setIsAutoCrawler(val);
                form.setFieldsValue({ isAutoCrawler: val });
              }}
            />
          </Form.Item>
        </Form>
      </div>
    </Modal>
  );
};

export default TopicCreate;
