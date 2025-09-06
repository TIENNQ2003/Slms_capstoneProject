import { useEffect, useState } from 'react';
import { FilterBarFirst } from '../components/Filter/FilterBarFirst';
import { ActionToolbar } from '../components/Post/ActionToolBar';
import { PostList } from '../components/Post/PostList';
import { Pagination, Spin, Empty, message, Card, Typography } from 'antd';
import axiosInstance from '../configs/AxiosConfig';
import { ContainerOutlined } from '@ant-design/icons';
import qs from 'qs';
import { useSearchParams } from 'react-router-dom';
export const PostsPage = () => {
  const [dateRange, setDateRange] = useState<[string?, string?]>();
  const [posts, setPosts] = useState<any[]>([]);
  const [loading, setLoading] = useState<boolean>(false);

  const [selectedTopics, setSelectedTopics] = useState<string[]>([]);
  const [selectedObjects, setSelectedObjects] = useState<string[]>([]);
  const [selectedSources, setSelectedSources] = useState<string[]>([]);
  const [sentiments, setSentiments] = useState<string[]>([]);
  const [mediaEffects, setMediaEffects] = useState<string[]>([]);
  const [mediaCrises, setMediaCrises] = useState<string[]>([]);
  const [keyword, setKeyword] = useState<string>('');

  const [viewMode, setViewMode] = useState<'grid' | 'list'>('grid');
  const [sort, setSort] = useState<'newest' | 'oldest'>('newest');

  const [currentPage, setCurrentPage] = useState<number>(1);
  const [pageSize, setPageSize] = useState<number>(9);
  const [totalItems, setTotalItems] = useState<number>(0);

  const [topicsData, setTopicsData] = useState<
    { label: string; value: string }[]
  >([]);
  const [objectsData, setObjectsData] = useState<
    { label: string; value: string }[]
  >([]);
  const [topicsLoading, setTopicsLoading] = useState(false);
  const [objectsLoading, setObjectsLoading] = useState(false);
  const [topicsPagination, setTopicsPagination] = useState({
    pageIndex: 1,
    pageSize: 10,
    totalCount: 0,
    hasMore: true,
  });
  const [objectsPagination, setObjectsPagination] = useState({
    pageIndex: 1,
    pageSize: 10,
    totalCount: 0,
    hasMore: true,
  });

  const [searchParams] = useSearchParams();

  useEffect(() => {
    const topicIds = searchParams.getAll('topicIds');
    const objectIds = searchParams.getAll('objectIds');
    const platforms = searchParams.getAll('platforms');
    const sentiments = searchParams.getAll('sentiments');
    const mediaEffects = searchParams.getAll('mediaEffects');
    const mediaCrises = searchParams.getAll('mediaCrises');
    const searchTitle = searchParams.get('searchTitle');
    const sortField = searchParams.get('sortField');
    const sortOrder = searchParams.get('sortOrder');
    const pageIndex = parseInt(searchParams.get('pageIndex') || '1');
    const pageSize = parseInt(searchParams.get('pageSize') || '9');

    setSelectedTopics(topicIds);
    setSelectedObjects(objectIds);
    setSelectedSources(platforms);
    setSentiments(sentiments);
    setMediaEffects(mediaEffects);
    setMediaCrises(mediaCrises);
    setKeyword(searchTitle || '');
    setSort(sortOrder === 'asc' ? 'oldest' : 'newest');
    setCurrentPage(pageIndex);
    setPageSize(pageSize);
  }, []);

  const loadTopics = async (pageIndex = 1) => {
    if (topicsLoading) return;
    setTopicsLoading(true);
    try {
      const url = `/Topics/Listing?pageIndex=${pageIndex}&pageSize=${pageSize}`;
      const res = await axiosInstance.get(url);
      const newTopics = res.data.items.map((topic: any) => ({
        label: topic.name,
        value: topic.id,
      }));
      setTopicsData((prev) =>
        pageIndex === 1 ? newTopics : [...prev, ...newTopics]
      );
      setTopicsPagination((prev) => ({
        ...prev,
        pageIndex,
        totalCount: res.data.totalCount,
        hasMore: pageIndex * prev.pageSize < res.data.totalCount,
      }));
    } catch (error) {
      console.error('Failed to load topics:', error);
      message.error('Lỗi khi tải chuyên đề!');
    } finally {
      setTopicsLoading(false);
    }
  };

  const loadObjects = async (pageIndex = 1) => {
    if (objectsLoading) return;
    setObjectsLoading(true);
    try {
      const url = `/Objects/Listing?pageIndex=${pageIndex}&pageSize=${objectsPagination.pageSize}`;
      const res = await axiosInstance.get(url);
      const newObjects = res.data.items.map((object: any) => ({
        label: object.name,
        value: object.id,
        url: object.url,
      }));
      setObjectsData((prev) =>
        pageIndex === 1 ? newObjects : [...prev, ...newObjects]
      );
      setObjectsPagination((prev) => ({
        ...prev,
        pageIndex,
        totalCount: res.data.totalCount,
        hasMore: pageIndex * prev.pageSize < res.data.totalCount,
      }));
    } catch (error) {
      console.error('Failed to load objects:', error);
    } finally {
      setObjectsLoading(false);
    }
  };

  const handleTopicPopupScroll = async (e: React.UIEvent<HTMLDivElement>) => {
    const { scrollTop, scrollHeight, clientHeight } = e.currentTarget;
    const isNearBottom = scrollHeight - scrollTop <= clientHeight * 1.5;
    if (isNearBottom && topicsPagination.hasMore && !topicsLoading) {
      await loadTopics(topicsPagination.pageIndex + 1);
    }
  };

  const handleObjectPopupScroll = async (e: React.UIEvent<HTMLDivElement>) => {
    const { scrollTop, scrollHeight, clientHeight } = e.currentTarget;
    const isNearBottom = scrollHeight - scrollTop <= clientHeight * 1.5;
    if (isNearBottom && objectsPagination.hasMore && !objectsLoading) {
      await loadObjects(objectsPagination.pageIndex + 1);
    }
  };

  const fetchPosts = async (forExport = false): Promise<any[]> => {
    if (!forExport) setLoading(true);
    try {
      const filters = {
        pageIndex: forExport ? 1 : currentPage,
        pageSize: forExport ? 10000 : pageSize, // Lấy tối đa 10.000 bài khi export
        searchTitle: keyword || undefined,
        topicIds: selectedTopics,
        objectIds: selectedObjects,
        platforms: selectedSources.map(Number),
        sentiments: sentiments.map(Number),
        mediaEffects: mediaEffects.map(Number),
        mediaCrises: mediaCrises.map(Number),
        fromDate: dateRange?.[0],
        toDate: dateRange?.[1],
        sortField: 'PublishDate',
        sortOrder: sort === 'newest' ? 'desc' : 'asc',
      };

      const cleanedParams = Object.fromEntries(
        Object.entries(filters).filter(([_, v]) => v !== undefined && v !== null)
      );

      const res = await axiosInstance.get(`/Posts/Listing`, {
        params: cleanedParams,
        paramsSerializer: (params) =>
          qs.stringify(params, { arrayFormat: 'repeat' }),
      });

      const items = res.data.items || [];

      if (!forExport) {
        setPosts(items);
        setTotalItems(res.data.totalCount || 0);
      }

      return items;
    } catch (error) {
      console.error('Failed to fetch posts:', error);
      return [];
    } finally {
      if (!forExport) setLoading(false);
    }
  };
  const handlerDownloadPdf = async () => {
    try {
      const res = await axiosInstance.post('/ExportToPdfs/media-calculation', {}, {
        responseType: 'blob',
      });

      const blob = new Blob([res.data], { type: 'application/zip' });
      const url = window.URL.createObjectURL(blob);

      const link = document.createElement('a');
      link.href = url;
      link.download = 'SLMS_Media_Calculation.zip';
      link.click();

      window.URL.revokeObjectURL(url);
    } catch (err) {
      message.error('Không thể tải tài liệu');
    }
  };
  const handleExport = async () => {
    try {
      const allData = await fetchPosts(true); // 👉 lấy toàn bộ bài viết, không phân trang

      if (!allData.length) {
        message.warning('Không có dữ liệu để export!');
        return;
      }

      const sanitizeText = (str: string) =>
        str
          .normalize('NFD')
          .replace(/[\u0300-\u036f]/g, '')
          .replace(/[^\w\s]/gi, '')
          .replace(/\s+/g, '_');

      const topicIdsInData = Array.from(new Set(allData.map((post) => post.topicId)));
      const topicNames = topicIdsInData
        .map((id) => topicsData.find((t) => t.value === id)?.label)
        .filter(Boolean) as string[];

      const sanitizedTopicNames = topicNames.length
        ? topicNames.map(sanitizeText).join('_va_')
        : 'chua_chon_chuyen_de';

      const response = await axiosInstance.post(
        '/ExportToExcels/ExportToExcelFile',
        {
          title: `Danh sách bài viết chuyên đề: ${topicNames.join(', ')}`,
          listToExport: allData,
          targetType: 2,
        },
        {
          responseType: 'blob',
        }
      );

      const blob = new Blob([response.data], {
        type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet',
      });

      const url = window.URL.createObjectURL(blob);
      const link = document.createElement('a');
      link.href = url;
      link.download = `danh_sach_bai_viet_chuyen_de_${sanitizedTopicNames}.xlsx`;
      link.click();
      window.URL.revokeObjectURL(url);

      message.success('Xuất file Excel thành công!');
    } catch (error) {
      console.error(error);
      message.error('Xuất file Excel thất bại!');
    }
  };

  useEffect(() => {
    fetchPosts();
    loadTopics();
    loadObjects();
  }, []);

  useEffect(() => {
    fetchPosts();
  }, [
    currentPage,
    pageSize,
    selectedTopics,
    selectedObjects,
    selectedSources,
    keyword,
    dateRange,
    sentiments,
    mediaEffects,
    mediaCrises,
    sort,
  ]);
  useEffect(() => {
    setCurrentPage(1);
  }, [
    selectedTopics,
    selectedObjects,
    selectedSources,
    sentiments,
    mediaEffects,
    mediaCrises,
    keyword,
    dateRange,
    sort,
  ]);
  const handleSearch = () => {
    setCurrentPage(1);
    fetchPosts();
  };

  return (
    <Card style={{ backgroundColor: 'rgb(253, 252, 252)' }}>
      <div className="mb-6">
        <Typography.Title level={3} style={{ marginBottom: '30px' }}>
          <ContainerOutlined />
          &nbsp;Quản lý tin bài
        </Typography.Title>
      </div>

      <FilterBarFirst
        posts={posts}
        topics={topicsData}
        objects={objectsData}
        sentiments={sentiments}
        onSentimentsChange={setSentiments}
        selectedTopics={selectedTopics}
        selectedObjects={selectedObjects}
        selectedSources={selectedSources}
        onTopicChange={setSelectedTopics}
        onObjectChange={setSelectedObjects}
        onSourceChange={setSelectedSources}
        mediaEffects={mediaEffects}
        mediaCrises={mediaCrises}
        onMediaEffectsChange={setMediaEffects}
        onMediaCrisesChange={setMediaCrises}
        keyword={keyword}
        onKeywordChange={setKeyword}
        dateRange={dateRange}
        onDateRangeChange={setDateRange}
        onSearch={handleSearch}
        onTopicPopupScroll={handleTopicPopupScroll}
        onObjectPopupScroll={handleObjectPopupScroll}
        topicsLoading={topicsLoading}
        objectsLoading={objectsLoading}
      />

      <ActionToolbar
        count={posts.length}
        onDownload={handlerDownloadPdf}
        onDelete={() => console.log('Delete selected')}
        onToggleView={() => setViewMode(viewMode === 'grid' ? 'list' : 'grid')}
        viewMode={viewMode}
        onSortChange={setSort}
        onDowloadPost={handleExport}
      />

      {loading ? (
        <div style={{ textAlign: 'center', marginTop: 40 }}>
          <Spin size="large" />
        </div>
      ) : posts.length === 0 ? (
        <Empty description="Không có bài viết nào" style={{ marginTop: 40 }} />
      ) : (
        <>
          <div style={{ marginBottom: 20 }}>
            Có tất cả: {totalItems} tin bài
          </div>
          <Typography.Paragraph
            className="ai-warning-text"
            style={{ marginTop: 16 }}
          >
            ⚠️ Phân tích các hiệu ứng truyền thông có thể thiếu sót dẫn đến
            không hoàn toàn chính xác. Hãy kiểm tra thông tin thật kỹ!
          </Typography.Paragraph>
          <PostList items={posts} setItems={setPosts} viewMode={viewMode} />
          <Pagination
            current={currentPage}
            pageSize={pageSize}
            total={totalItems}
            showSizeChanger
            onChange={(page, size) => {
              setCurrentPage(page);
              setPageSize(size);
            }}
            style={{ marginTop: 16, textAlign: 'center' }}
          />
        </>
      )}
    </Card>
  );
};
