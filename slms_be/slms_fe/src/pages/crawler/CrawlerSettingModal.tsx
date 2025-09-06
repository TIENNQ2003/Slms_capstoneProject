import { Modal, message, Card, Switch, Tooltip, Button } from 'antd';
import { useEffect, useState } from 'react';
import { CrawlerSettings } from '../../types/crawler/interface/crawler.interface';
import axiosInstance from '../../configs/AxiosConfig';

interface Props {
  visible: boolean;
  settings: CrawlerSettings;
  onClose: () => void;
  onSave: (newSettings: CrawlerSettings) => void;
}

interface UserCrawlSetting {
  id?: string;
  name?: string;
  type?: string;
  content?: string;
  value?: string;
  isActive?: boolean;
  description?: string;
  crawlAll?: boolean;
}

const CrawlerSettingsModal = ({ visible, onClose }: Props) => {
  const [userCrawlList, setUserCrawlList] = useState<UserCrawlSetting[]>([]);
  const [loading, setLoading] = useState(false);
  // Thay đổi: Sử dụng Map để lưu state cho từng item riêng biệt
  const [editStates, setEditStates] = useState<
    Map<
      string,
      {
        isActive: boolean;
        crawlAll: boolean;
        value: string;
      }
    >
  >(new Map());

  const getUserCrawlList = async () => {
    setLoading(true);
    try {
      const res = await axiosInstance.get('/UserSettings/ViewUserCrawlSetting');
      setUserCrawlList(res.data.items || []);
    } catch (error) {
      setUserCrawlList([]);
      console.error('Có lỗi đã xảy ra khi lấy cài đặt thu thập');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    if (visible) {
      getUserCrawlList();
    }
  }, [visible]);

  const handleSaveAll = async () => {
    try {
      const requests = [];

      // Tạo mảng requests từ editStates
      for (const [itemId, editState] of editStates) {
        const item = userCrawlList.find((i) => i.id === itemId);
        if (item) {
          requests.push({
            type: item.type,
            value: editState.crawlAll ? '' : editState.value,
            isActive: editState.isActive,
            crawlAll: editState.crawlAll,
          });
        }
      }

      if (requests.length === 0) {
        message.warning('Không có thay đổi nào để lưu');
        return;
      }

      const res = await axiosInstance.post(
        '/UserSettings/ConfigUserCrawlSetting',
        { requests }
      );

      if (res.status === 200) {
        message.success(`Cập nhật cài đặt thành công`);
        // Clear all edit states
        setEditStates(new Map());
        getUserCrawlList();
      }
    } catch (err) {
      message.error('Có lỗi đã xảy ra khi Cập nhật cài đặt');
    }
  };

  // Hàm để lấy edit state của một item
  const getEditState = (item: UserCrawlSetting) => {
    if (!item.id) return null;
    return (
      editStates.get(item.id) || {
        isActive: true,
        crawlAll: item.crawlAll || false,
        value: item.value || '',
      }
    );
  };

  // Hàm để update edit state của một item
  const updateEditState = (
    itemId: string,
    updates: Partial<{
      isActive: boolean;
      crawlAll: boolean;
      value: string;
    }>
  ) => {
    setEditStates((prev) => {
      const newStates = new Map(prev);
      const currentState = newStates.get(itemId) || {
        isActive: true,
        crawlAll: false,
        value: '',
      };
      newStates.set(itemId, { ...currentState, ...updates });
      return newStates;
    });
  };

  // Khi click vào card, khởi tạo edit state
  const handleEdit = (item: UserCrawlSetting) => {
    if (!item || !item.id) return;

    updateEditState(item.id, {
      isActive: item.isActive || false,
      crawlAll: item.crawlAll || false,
      value: item.value || '',
    });
  };

  const handleCrawlAllChange = (itemId: string, checked: boolean) => {
    updateEditState(itemId, {
      crawlAll: checked,
      value: checked
        ? ''
        : getEditState(userCrawlList.find((item) => item.id === itemId)!)
          ?.value || '',
    });
  };

  const handleValueChange = (itemId: string, value: string) => {
    updateEditState(itemId, { value });
  };

  const handleActiveChange = (itemId: string, checked: boolean) => {
    updateEditState(itemId, { isActive: checked });
  };

  const cancelEdit = (itemId: string) => {
    const newEditStates = new Map(editStates);
    newEditStates.delete(itemId);
    setEditStates(newEditStates);
  };

  const cancelAllEdits = () => {
    setEditStates(new Map());
  };

  const hasAnyEdits = editStates.size > 0;

  return (
    <Modal
      title="Cài đặt thu thập dữ liệu"
      open={visible}
      onCancel={() => {
        setEditStates(new Map()); // Clear all edit states
        onClose();
      }}
      footer={null}
      width={800}
    >
      <div
        className="space-y-4"
        style={{ display: 'flex', flexDirection: 'column', gap: 2 }}
      >
        {/* Danh sách setting crawl */}
        {loading ? (
          <div>Đang tải...</div>
        ) : userCrawlList.length === 0 ? (
          <Card style={{ marginBottom: 12, textAlign: 'center' }}>
            Không có cài đặt nào
          </Card>
        ) : (
          userCrawlList.map((item, idx) => {
            const editState = getEditState(item);
            const isEditing = item.id && editStates.has(item.id);

            return (
              <Tooltip
                title={item.description || ''}
                placement="top"
                key={item.id || idx}
              >
                <Card
                  style={{
                    marginBottom: 20,
                    borderRadius: 8,
                    boxShadow: isEditing
                      ? '0 4px 16px 0 rgba(24,144,255,0.2)'
                      : '0 2px 8px 0 rgba(24,144,255,0.08)',
                    cursor: 'pointer',
                    minHeight: 56,
                    padding: 12,
                    transition: 'box-shadow 0.2s',
                    border: isEditing
                      ? '1px solid #1890ff'
                      : '1px solid #f0f0f0',
                  }}
                  hoverable
                  onClick={() => !isEditing && handleEdit(item)}
                >
                  <div
                    style={{
                      display: 'flex',
                      alignItems: 'center',
                      gap: 24,
                      minWidth: 0,
                    }}
                  >
                    <div
                      style={{
                        display: 'flex',
                        flexDirection: 'column',
                        flex: 1,
                        minWidth: 0,
                        gap: '16px',
                      }}
                    >
                      <span
                        style={{
                          fontWeight: 400,
                          fontSize: 15,
                          color: '#222',
                          lineHeight: 1.2,
                        }}
                      >
                        {item.name}
                      </span>
                      <div
                        style={{
                          display: 'flex',
                          alignItems: 'center',
                          gap: 8,
                          margin: '2px 0 4px 0',
                        }}
                      >
                        <span style={{ color: '#888', fontSize: 13 }}>
                          Thu thập tất cả
                        </span>
                        <Switch
                          checked={editState?.crawlAll || false}
                          onChange={
                            isEditing && item.id
                              ? (checked) =>
                                handleCrawlAllChange(item.id!, checked)
                              : undefined
                          }
                          checkedChildren="Bật"
                          unCheckedChildren="Tắt"
                          size="small"
                          onClick={(e: any) => e.stopPropagation()}
                          disabled={!isEditing}
                        />
                      </div>
                    </div>
                    <div
                      style={{ display: 'flex', alignItems: 'center', gap: 8 }}
                    >
                      {/* Logic hiển thị input hoặc span */}
                      {isEditing && !editState?.crawlAll ? (
                        <input
                          type="number"
                          value={editState?.value || ''}
                          onChange={(e) => {
                            const val = e.target.value.replace(/[^\d]/g, '');
                            if (item.id) handleValueChange(item.id, val);
                          }}
                          style={{
                            width: 80,
                            padding: 6,
                            borderRadius: 4,
                            border: '1px solid #1890ff',
                            background: 'white',
                          }}
                          onClick={(e) => e.stopPropagation()}
                          placeholder="Nhập số"
                        />
                      ) : (
                        <span
                          style={{
                            color: '#888',
                            fontWeight: 500,
                            fontSize: 13,
                            minWidth: 32,
                            textAlign: 'right',
                            whiteSpace: 'nowrap',
                            border: '1px solid #f0f0f0',
                            backgroundColor:
                              (isEditing && editState?.crawlAll) ||
                                (!isEditing && item.crawlAll)
                                ? '#f5f5f5'
                                : 'mintcream',
                            borderRadius: 4,
                            padding: '2px 8px',
                          }}
                        >
                          {(isEditing && editState?.crawlAll) ||
                            (!isEditing && item.crawlAll)
                            ? 'Tất cả'
                            : editState?.value || item.value || '0'}
                        </span>
                      )}

                      {/* <Switch
                        checked={editState?.isActive || false}
                        onChange={
                          isEditing && item.id
                            ? (checked) => handleActiveChange(item.id!, checked)
                            : undefined
                        }
                        checkedChildren="Bật"
                        unCheckedChildren="Tắt"
                        size="small"
                        style={{ marginLeft: 8 }}
                        onClick={(e: any) => e.stopPropagation()}
                        disabled={!isEditing}
                      /> */}
                    </div>
                  </div>

                  {/* Buttons chỉ hiện khi đang edit */}
                  {isEditing && (
                    <div
                      style={{
                        display: 'flex',
                        justifyContent: 'flex-end',
                        marginTop: 16,
                        paddingTop: 16,
                        borderTop: '1px solid #f0f0f0',
                      }}
                    >
                      <Button
                        size="small"
                        onClick={(e) => {
                          e.stopPropagation();
                          if (item.id) cancelEdit(item.id);
                        }}
                      >
                        Hủy
                      </Button>
                    </div>
                  )}
                </Card>
              </Tooltip>
            );
          })
        )}

        {/* Buttons Lưu tất cả / Hủy tất cả */}
        {hasAnyEdits && (
          <div
            style={{
              display: 'flex',
              justifyContent: 'flex-end',
              marginTop: 24,
              paddingTop: 16,
              borderTop: '2px solid #f0f0f0',
            }}
          >
            <Button
              type="primary"
              onClick={handleSaveAll}
              style={{ marginRight: 8 }}
            >
              Lưu tất cả ({editStates.size})
            </Button>
            <Button onClick={cancelAllEdits}>Hủy tất cả</Button>
          </div>
        )}
      </div>
    </Modal>
  );
};

export default CrawlerSettingsModal;
