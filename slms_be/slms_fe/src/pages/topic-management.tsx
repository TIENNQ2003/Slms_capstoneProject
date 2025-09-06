import { Typography, Flex, Input, Button, Modal, message, Card } from 'antd';
import {
  FileTextOutlined,
  SearchOutlined,
  DeleteOutlined,
} from '@ant-design/icons';
import { HeaderBar } from '../components/Topic/HeaderBar';
import PaginationTable from '../components/Topic/topic-table.tsx';
import React, { useState, useEffect, useCallback } from 'react';
import {
  TopicCreate,
  TopicEdit,
  TopicDetail,
} from '../components/Topic/TopicModal';
import axiosInstance from '../configs/AxiosConfig';

export interface TopicDataType {
  id: string;
  name: string;
  userId: string;
  createdDate: string;
  updatedDate: string | null;
  lastCrawlDate: string;
  objectIds: string[];
  keywordsList: Array<{ id: string; keyword: string }>;
  settingsList: Array<{ id: string; crawlTime: string }>;
  searchType: boolean;
}

export const SitemapPage = () => {
  const [topics, setTopics] = useState<TopicDataType[]>([]);
  const [loading, setLoading] = useState(false);
  const [currentPage, setCurrentPage] = useState(1);
  const [totalCount, setTotalCount] = useState(0);
  const [pageSize, setPageSize] = useState(10);
  const [isHeaderBarModalOpen, setIsHeaderBarModalOpen] = useState(false);
  const [headerBarModalMode, setHeaderBarModalMode] = useState<
    'add' | 'update' | 'view'
  >('add');
  const [editingTopicData, setEditingTopicData] = useState<
    TopicDataType | undefined
  >(undefined);
  const [currentSearchValue, setCurrentSearchValue] = useState('');
  const [selectedRowKeys, setSelectedRowKeys] = useState<React.Key[]>([]);
  const [deleting, setDeleting] = useState(false);
  const [deletingRowId, setDeletingRowId] = useState<string | null>(null);

  const fetchTopics = async (pageIndex: number, search: string) => {
    setLoading(true);
    try {
      const url = `/Topics/Listing?pageIndex=${pageIndex}&pageSize=${pageSize}${
        search ? `&searchName=${search}` : ''
      }`;
      const response = await axiosInstance.get(url);
      const data = response.data;
      setTopics(data.items);
      setTotalCount(data.totalCount);
      // setCurrentPage(data.pageIndex);
    } catch (error) {
      console.error('Error fetching topics:', error);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchTopics(currentPage, currentSearchValue);
  }, [currentPage, currentSearchValue, pageSize]);

  const handlePageChange = useCallback((page: number, newPageSize?: number) => {
    setCurrentPage(page);
    if (newPageSize) {
      setPageSize(newPageSize);
    }
  }, []);

  const handleSearch = useCallback((value: string) => {
    setCurrentSearchValue(value);
    setCurrentPage(1);
  }, []);

  const handleAddNewTopic = useCallback(() => {
    setHeaderBarModalMode('add');
    setEditingTopicData(undefined);
    setIsHeaderBarModalOpen(true);
  }, []);

  const handleEditTopic = useCallback((topic: TopicDataType) => {
    setHeaderBarModalMode('update');
    setEditingTopicData(topic);
    setIsHeaderBarModalOpen(true);
  }, []);

  const handleViewTopic = useCallback((topic: TopicDataType) => {
    setHeaderBarModalMode('view');
    setEditingTopicData(topic);
    setIsHeaderBarModalOpen(true);
  }, []);

  const handleCloseHeaderBarModal = useCallback(() => {
    setIsHeaderBarModalOpen(false);
    setEditingTopicData(undefined);
    // fetchTopics(currentPage, currentSearchValue);
  }, []);

  const handleDeleteTopics = useCallback(() => {
    Modal.confirm({
      title: `Bạn có chắc chắn muốn xóa ${selectedRowKeys.length} chuyên đề?`,
      content: 'Hành động này không thể hoàn tác.',
      okText: 'Xóa',
      okType: 'danger',
      cancelText: 'Hủy',
      onOk: async () => {
        setDeleting(true);
        try {
          await axiosInstance.delete('/Topics/DeleteTopics', {
            data: { Ids: selectedRowKeys },
          });
          message.success('Xóa chuyên đề thành công!');
          setSelectedRowKeys([]);
          fetchTopics(currentPage, currentSearchValue);
        } catch (err) {
          message.error('Xóa chuyên đề thất bại!');
        } finally {
          setDeleting(false);
        }
      },
    });
  }, [selectedRowKeys, fetchTopics, currentPage, currentSearchValue]);

  const handleDeleteSingleTopic = useCallback(
    async (record: TopicDataType) => {
      setDeletingRowId(record.id);
      try {
        await axiosInstance.delete('/Topics/DeleteTopics', {
          data: { Ids: [record.id] },
        });
        message.success('Xóa chuyên đề thành công!');
        fetchTopics(currentPage, currentSearchValue);
      } catch (err) {
        message.error('Xóa chuyên đề thất bại!');
      } finally {
        setDeletingRowId(null);
      }
    },
    [fetchTopics, currentPage, currentSearchValue]
  );

  return (
    <Card>
      <Flex vertical gap="middle">
        <Typography.Title level={3}>
          <FileTextOutlined /> Quản lý chuyên đề
        </Typography.Title>

        <Flex align="center" justify="space-between">
          <HeaderBar
            onAddNew={handleAddNewTopic}
            totalRecords={totalCount}
            selectedRowKeys={selectedRowKeys}
            deleting={deleting}
            onDeleteTopics={handleDeleteTopics}
          />
        </Flex>
        {headerBarModalMode === 'add' && (
          <TopicCreate
            open={isHeaderBarModalOpen}
            onClose={handleCloseHeaderBarModal}
            onSuccess={() => fetchTopics(currentPage, currentSearchValue)}
          />
        )}
        {headerBarModalMode === 'update' && editingTopicData && (
          <TopicEdit
            open={isHeaderBarModalOpen}
            onClose={handleCloseHeaderBarModal}
            onSuccess={() => {
              setCurrentPage(1);
              fetchTopics(1, currentSearchValue);
            }}
            initialData={editingTopicData}
          />
        )}
        {headerBarModalMode === 'view' && editingTopicData && (
          <TopicDetail
            open={isHeaderBarModalOpen}
            onClose={handleCloseHeaderBarModal}
            initialData={editingTopicData}
          />
        )}
        <Input.Search
          placeholder="Tìm kiếm chuyên đề theo tên"
          allowClear
          enterButton
          style={{ width: 300, marginBottom: 16 }}
          onSearch={handleSearch}
          onChange={(e) => setCurrentSearchValue(e.target.value)}
          value={currentSearchValue}
        />
        <PaginationTable
          data={topics}
          loading={loading}
          currentPage={currentPage}
          totalCount={totalCount}
          onPageChange={handlePageChange}
          onEdit={handleEditTopic}
          onView={handleViewTopic}
          onDelete={handleDeleteSingleTopic}
          pageSize={pageSize}
          propSelectedRowKeys={selectedRowKeys}
          propOnSelectedRowKeysChange={setSelectedRowKeys}
          deletingRowId={deletingRowId}
        />
      </Flex>
    </Card>
  );
};
