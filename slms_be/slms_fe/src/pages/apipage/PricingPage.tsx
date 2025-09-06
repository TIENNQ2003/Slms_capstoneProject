// pages/UpgradePlanPage.tsx
import { useEffect, useState } from "react";
import {
  Card,
  Input,
  Button,
  Typography,
  message,
  Spin,
  Space,
  Select,
} from "antd";
import { CheckCircleOutlined, FacebookFilled, GoogleCircleFilled, LinkOutlined, OpenAIFilled, QuestionCircleOutlined, TikTokFilled, YoutubeFilled } from "@ant-design/icons";
import axios from "axios";
import axiosInstance from "../../configs/AxiosConfig";

const { Title, Text } = Typography;

const PLATFORM_DOCS: Record<string, string> = {
  Youtube: "https://console.cloud.google.com/",
  Facebook: "https://developers.facebook.com/",
  OpenAI: "https://platform.openai.com/account/api-keys",
  Google: "https://console.cloud.google.com/",
  GoogleNews: "https://console.cloud.google.com/",
  Tiktok: "https://developers.tiktok.com/",
};

interface ApiKeyItem {
  id: string;
  platform: string;
  apiKey: string;
  isActive: boolean;
}

const UpgradePlanPage = () => {
  const [apiKeys, setApiKeys] = useState<ApiKeyItem[]>([]);
  const [loading, setLoading] = useState<boolean>(false);
  const [saving, setSaving] = useState<boolean>(false);
  const [touchedKeys, setTouchedKeys] = useState<Set<string>>(new Set());
  const { Option } = Select;
  const [filteredPlatform, setFilteredPlatform] = useState<string>("all");
  const userId = "27b8d3d4-56bf-4b12-5f8c-08ddb24198af";

  const fetchApiKeys = async () => {
    setLoading(true);
    try {
      const res = await axiosInstance.get(`/api-key/user?UserId=${userId}`
      );
      setApiKeys(res.data.items);
    } catch (err) {
      message.error('Có lỗi đã xảy ra khi lấy API');
    } finally {
      setLoading(false);
    }
  };
  const renderPlatform = (platform: string) => {
    switch (platform.toLowerCase()) {
      case "youtube":
        return (
          <span>
            <YoutubeFilled style={{ color: "#FF0000", marginRight: 6 }} />
            YouTube
          </span>
        );
      case "facebook":
        return (
          <span>
            <FacebookFilled style={{ color: "#1877F2", marginRight: 6 }} />
            Facebook
          </span>
        );
      case "tiktok":
        return (
          <span>
            <TikTokFilled style={{ color: "#000", marginRight: 6 }} />
            TikTok
          </span>
        );
      case "openai":
        return (
          <span>
            <OpenAIFilled style={{ color: "black", marginRight: 6 }} />
            OpenAI
          </span>
        );
      case "google":
        return (
          <span>
            <GoogleCircleFilled style={{ color: "#4040ff", marginRight: 6 }} />
            Google
          </span>
        );
      case "googlenews":
        return (
          <span>
            <GoogleCircleFilled style={{ color: "#4040ff", marginRight: 6 }} />
            GoogleNews
          </span>
        );
      default:
        return (
          <span>
            <QuestionCircleOutlined style={{ marginRight: 6 }} />
            {platform}
          </span>
        );
    }
  };

  const handleChangeApiKey = (id: string, value: string) => {
    setApiKeys((prev) =>
      prev.map((item) =>
        item.id === id ? { ...item, apiKey: value } : item
      )
    );
    setTouchedKeys((prev) => new Set(prev).add(id));
  };

  const handleSave = async (item: ApiKeyItem) => {
    setSaving(true);
    try {
      await axiosInstance.put(`/api-key/${item.id}`, {
        platform: item.platform,
        apiKey: item.apiKey
      });
      message.success(`Đã cập nhật ${item.platform}`);
    } catch (err) {
      message.error(`Lỗi khi lưu ${item.platform}`);
    } finally {
      setSaving(false);
    }
  };

  useEffect(() => {
    fetchApiKeys();
  }, []);

  return (
    <div style={{ padding: 32 }}>
      <Title level={3}>Thiết lập API theo nền tảng</Title>
      <Text>
        Để sử dụng tính năng crawling trên server riêng, bạn cần cấu hình API
        key cho từng nền tảng.
      </Text>
      <div style={{ marginTop: 16 }}>
        <Text strong>Lọc theo nền tảng:</Text>
        <Select
          value={filteredPlatform}
          style={{ width: 200, marginLeft: 12 }}
          onChange={(value) => setFilteredPlatform(value)}
        >
          <Option value="all">Tất cả</Option>
          {[...new Set(apiKeys.map(k => k.platform))].map((platform) => (
            <Option key={platform} value={platform}>
              {platform}
            </Option>
          ))}
        </Select>
      </div>
      <Spin spinning={loading}>
        <div
          style={{
            marginTop: 24,
            display: "flex",
            flexDirection: "column",
            gap: 24,
          }}
        >
          {apiKeys
            .filter((item) => filteredPlatform === "all" || item.platform === filteredPlatform)
            .map((item) => (
              <Card
                key={item.id}
                title={
                  <Space>
                    {renderPlatform(item.platform)}
                    {item.isActive && (
                      <CheckCircleOutlined style={{ color: "green" }} />
                    )}
                  </Space>
                }
                extra={
                  <a
                    href={PLATFORM_DOCS[item.platform]}
                    target="_blank"
                    rel="noreferrer"
                  >
                    <LinkOutlined /> Tới trang thanh toán
                  </a>
                }
              >
                <Text strong>API Key:</Text>
                <Input.Password
                  value={item.apiKey}
                  placeholder={`Nhập API key cho ${item.platform}`}
                  onChange={(e) =>
                    handleChangeApiKey(item.id, e.target.value)
                  }
                />
                <div style={{ display: 'flex', flexDirection: 'row-reverse', gap: '20px', alignItems: 'center', marginTop: '20px' }}>
                  <Button
                    type="primary"
                    style={{
                      width: 70,
                      borderRadius: '8px',
                      opacity: touchedKeys.has(item.id) ? 1 : 0.5,
                      pointerEvents: touchedKeys.has(item.id) ? 'auto' : 'none',
                    }}
                    loading={saving}
                    disabled={!touchedKeys.has(item.id)}
                    onClick={() => handleSave(item)}
                  >
                    Lưu
                  </Button>
                </div>
              </Card>
            ))}
        </div>
      </Spin>
    </div>
  );
};

export default UpgradePlanPage;
