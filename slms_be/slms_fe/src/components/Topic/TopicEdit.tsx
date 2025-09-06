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
import { TopicDataType } from '../../pages/topic-management.tsx';

interface ObjectShortViewModel {
  id: string;
  name: string;
  objectPlatform: number;
}

type SelectedObjectsType = Record<string, ObjectShortViewModel[]>;

interface TopicEditProps {
  open: boolean;
  onClose: () => void;
  onSuccess: () => void;
  initialData: TopicDataType & { objects?: ObjectShortViewModel[] };
}

export const TopicEdit: React.FC<TopicEditProps> = ({
  open,
  onClose,
  onSuccess,
  initialData,
}) => {
  const [form] = Form.useForm();
  const [keywords, setKeywords] = useState<string[]>(
    initialData?.keywordsList.map((item) => item.keyword) || ['']
  );
  const [searchTypeInt, setSearchTypeInt] = useState<number>(
    typeof initialData.searchType === 'number' ? initialData.searchType : 0
  );
  const [selectedObjects, setSelectedObjects] = useState<SelectedObjectsType>({
    tiktok: [],
    youtube: [],
    facebook: [],
    google: [],
  });

  const [crawlDateFrom, setCrawlDateFrom] = useState<dayjs.Dayjs | null>(null);

  // State lưu object đã chọn mới (ngoài initialData.objects)
  const [extraObjects, setExtraObjects] = useState<ObjectShortViewModel[]>([]);

  const [loading, setLoading] = useState(false);

  // Thêm state errorIndexes
  const [errorIndexes, setErrorIndexes] = useState<number[]>([]);

  const [isAutoCrawler, setIsAutoCrawler] = useState<boolean>(
    (initialData as any)?.isAutoCrawler ?? false
  );

  useEffect(() => {
    if (initialData) {
      form.setFieldsValue({
        topicName: initialData.name,
        crawlDateFrom: (initialData as any).crawlDateFrom
          ? dayjs((initialData as any).crawlDateFrom)
          : null,
        isAutoCrawler: (initialData as any)?.isAutoCrawler ?? false,
      });
      setKeywords(initialData.keywordsList.map((item) => item.keyword));
      setCrawlTimes(
        initialData.settingsList && initialData.settingsList.length > 0
          ? initialData.settingsList.map((s) => dayjs(s.crawlTime, 'HH:mm:ss'))
          : [getDefaultCrawlTime()]
      );
      setCrawlDateFrom(
        (initialData as any).crawlDateFrom
          ? dayjs((initialData as any).crawlDateFrom)
          : null
      );
      setSearchTypeInt(
        typeof initialData.searchType === 'number' ? initialData.searchType : 0
      );
      setIsAutoCrawler((initialData as any)?.isAutoCrawler ?? false);
    }
  }, [initialData, form]);

  useEffect(() => {
    if (initialData?.objects && Array.isArray(initialData.objects)) {
      const newSelectedObjects: SelectedObjectsType = {
        tiktok: [],
        youtube: [],
        facebook: [],
        google: [],
      };
      initialData.objects.forEach((obj) => {
        switch (obj.objectPlatform) {
          case 0:
            newSelectedObjects.facebook.push(obj);
            break;
          case 1:
            newSelectedObjects.tiktok.push(obj);
            break;
          case 2:
            newSelectedObjects.youtube.push(obj);
            break;
          case 3:
            newSelectedObjects.google.push(obj);
            break;
        }
      });
      setSelectedObjects(newSelectedObjects);
    } else if (searchTypeInt === 0) {
      setSelectedObjects({ tiktok: [], youtube: [], facebook: [], google: [] });
    }
  }, [initialData, searchTypeInt]);

  const handleOk = async () => {
    const emptyIndex = keywords.findIndex((k) => k.trim() === '');
    if (emptyIndex !== -1) {
      setErrorIndexes([emptyIndex]);
      message.error('Vui lòng nhập đầy đủ từ khóa');
      return;
    }
    // Kiểm tra trùng từ khóa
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
    // Validate nguồn cụ thể
    if (searchTypeInt === 1) {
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
      // Kiểm tra trùng crawlTimes trước khi submit
      const timeSet = new Set(crawlTimes.map((t) => t.format('HH:mm')));
      if (timeSet.size !== crawlTimes.length) {
        message.error('Trùng lặp thời gian thu thập');
        setLoading(false);
        return;
      }
      // Tạo formattedSettingsList sau khi validate
      const formattedSettingsList = crawlTimes.map((currentTime) => {
        const currentTimeString = currentTime.format('HH:mm:ss');
        const existingSetting = initialData?.settingsList.find(
          (item) => item.crawlTime === currentTimeString
        );
        return {
          id: existingSetting ? existingSetting.id : null,
          crawlTime: currentTimeString,
        };
      });
      // Tạo requestBody sau khi validate
      const formattedKeywordsList = keywords.filter((k) => k.trim() !== '');
      const requestBody = {
        id: initialData.id,
        name: values.topicName,
        objectIds: [
          ...selectedObjects.tiktok.map((o) => o.id),
          ...selectedObjects.youtube.map((o) => o.id),
          ...selectedObjects.facebook.map((o) => o.id),
          ...selectedObjects.google.map((o) => o.id),
        ],
        keywordsList: formattedKeywordsList.map((currentKeyword) => {
          const existingKeyword = initialData?.keywordsList.find(
            (item) => item.keyword === currentKeyword
          );
          return {
            id: existingKeyword ? existingKeyword.id : null,
            keyword: currentKeyword,
          };
        }),
        settingsList: formattedSettingsList,
        searchType: searchTypeInt,
        crawlDateFrom: crawlDateFrom
          ? crawlDateFrom.format('YYYY-MM-DD')
          : null,
        isAutoCrawler: values.isAutoCrawler,
      };

      const response = await axiosInstance.put(
        `/Topics/UpdateTopic/${initialData.id}`,
        requestBody
      );

      if (response.data?.statusCode === '422') {
        message.error('Tên chuyên đề đã tồn tại trong hệ thống');
        setLoading(false);
        return;
      }

      if (response.data?.statusCode === '200') {
        message.success('Cập nhật chuyên đề thành công');
        onSuccess();
        onClose();
      } else {
        message.error(response.data?.message || 'Đã xảy ra lỗi khi cập nhật chuyên đề');
      }
    } catch (errorInfo) {
      message.error('Đã xảy ra lỗi khi cập nhật chuyên đề');
    } finally {
      setLoading(false);
    }
  };

  const handleCancel = () => {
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
    if (
      newKeywords.some(
        (k, i) =>
          i !== index &&
          k.trim().toLowerCase() === value.trim().toLowerCase() &&
          value.trim() !== ''
      )
    ) {
      message.error('Từ khóa này đã tồn tại trong hệ thống');
      return;
    }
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
    setSearchTypeInt(value);
    if (typeof value === 'number' && value === 0) {
      setSelectedObjects({
        tiktok: [],
        youtube: [],
        facebook: [],
        google: [],
      });
    }
  };

  const handleObjectChange = useCallback(
    (platform: string, value: ObjectShortViewModel[]) => {
      setSelectedObjects((prev) => ({ ...prev, [platform]: value }));
    },
    []
  );

  // Khởi tạo crawlTimes với mốc 30 phút gần nhất nếu không có settingsList
  const getDefaultCrawlTime = () => {
    const now = dayjs();
    const minute = now.minute();
    return minute < 30
      ? now.minute(30).second(0)
      : now.add(1, 'hour').minute(0).second(0);
  };
  const [crawlTimes, setCrawlTimes] = useState<dayjs.Dayjs[]>(
    initialData?.settingsList && initialData.settingsList.length > 0
      ? initialData.settingsList.map((s) => dayjs(s.crawlTime, 'HH:mm:ss'))
      : [getDefaultCrawlTime()]
  );

  // Hàm lấy tên object đã chọn cho input
  const renderSelectedTags = (platform: string) => {
    const objects = selectedObjects[platform] || [];
    if (objects.length === 0) return '';
    if (objects.length <= 2) return objects.map((o) => o.name).join(', ');
    return `${objects[0].name}, ${objects[1].name} +${objects.length - 2
      } nguồn khác`;
  };
  // Hàm lấy tên object đã chọn cho tooltip
  const getFullSelectedTags = (platform: string) => {
    const objects = selectedObjects[platform] || [];
    return objects.map((o) => o.name).join(', ');
  };

  return (
    <Modal
      title="Chỉnh sửa chuyên đề"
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
          Cập nhật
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
                  searchTypeInt === 0 ||
                    (searchTypeInt > 0 &&
                      (selectedObjects.tiktok.length > 0 ||
                        selectedObjects.youtube.length > 0 ||
                        selectedObjects.facebook.length > 0 ||
                        selectedObjects.google.length > 0))
                    ? Promise.resolve()
                    : Promise.reject(
                      'Vui lòng chọn ít nhất một đối tượng hoặc "Tìm kiếm tất cả"'
                    ),
              },
            ]}
          >
            <Radio.Group
              onChange={handleSearchTypeChange}
              value={searchTypeInt}
            >
              <Radio value={0}>Tất cả các nguồn</Radio>
              <Radio value={1}>Nguồn cụ thể</Radio>
            </Radio.Group>
          </Form.Item>

          {searchTypeInt > 0 && (
            <>
              <PlatformDropdown
                platform="tiktok"
                selectedObjects={selectedObjects.tiktok}
                handleObjectChange={handleObjectChange}
                isViewMode={false}
                renderSelectedTags={renderSelectedTags}
                getFullSelectedTags={getFullSelectedTags}
              />
              <PlatformDropdown
                platform="youtube"
                selectedObjects={selectedObjects.youtube}
                handleObjectChange={handleObjectChange}
                isViewMode={false}
                renderSelectedTags={renderSelectedTags}
                getFullSelectedTags={getFullSelectedTags}
              />
              <PlatformDropdown
                platform="facebook"
                selectedObjects={selectedObjects.facebook}
                handleObjectChange={handleObjectChange}
                isViewMode={false}
                renderSelectedTags={renderSelectedTags}
                getFullSelectedTags={getFullSelectedTags}
              />
              <PlatformDropdown
                platform="google"
                selectedObjects={selectedObjects.google}
                handleObjectChange={handleObjectChange}
                isViewMode={false}
                renderSelectedTags={renderSelectedTags}
                getFullSelectedTags={getFullSelectedTags}
              />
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
                message: 'Vui lòng chọn ngày bắt đầu thu thập',
              },
            ]}
          >
            <DatePicker
              value={form.getFieldValue('crawlDateFrom')}
              onChange={(date) => {
                setCrawlDateFrom(date);
                form.setFieldsValue({ crawlDateFrom: date });
              }}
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

export default TopicEdit;
