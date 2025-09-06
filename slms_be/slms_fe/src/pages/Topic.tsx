import { useEffect, useState } from 'react';
import { FilterBar } from '../components/Filter/FilterBar';
import dayjs from 'dayjs';
import { ActionToolbar } from '../components/Post/ActionToolBar';
import { NewList } from '../components/Post/NewList';
import axiosInstance from '../configs/AxiosConfig';
import { PostItem } from '../modules/post/interface/ListPost';
import { convertSentiment } from '../helper/Topic';

export const AboutPage = () => {
  const [selectedTopic, setSelectedTopic] = useState<string>('');
  const [keyword, setKeyword] = useState<string>('');
  const [dateRange, setDateRange] = useState<[string, string]>();

  const [viewMode, setViewMode] = useState<'grid' | 'list'>('grid');
  const [sort, setSort] = useState<'newest' | 'oldest'>('newest');

  const [items, setItems] = useState<any[]>([]);

  const fetchPost = async () => {
    try {
      const response = await axiosInstance.get('/posts');

      const data = response.data;

      const mappedData = data.items.map((item: PostItem) => ({
        id: item.id,
        title: item.title,
        description: item.summaryContent,
        source: item.postPlatform,
        originUrl: item.originUrl,
        sentimentType: convertSentiment(item.sentimentType),
      }));

      setItems(mappedData);
    } catch (error) {
      console.error('Fetch post failed', error);
    }
  };

  useEffect(() => {
    fetchPost();
  }, []);

  const handleSearch = () => {
    fetchPost();
  };

  return (
    <div>
      <FilterBar
        selectedTopic={selectedTopic}
        onTopicChange={setSelectedTopic}
        keyword={keyword}
        onKeywordChange={setKeyword}
        dateRange={dateRange}
        onDateRangeChange={setDateRange}
        onSearch={handleSearch}
      />

      <ActionToolbar
        count={items.length}
        fromDate={dayjs(dateRange?.[0]).format('DD/MM/YYYY HH:mm')}
        toDate={dayjs(dateRange?.[1]).format('DD/MM/YYYY HH:mm')}
        onDownload={() => console.log('Download all')}
        onDelete={() => console.log('Delete selected')}
        onToggleView={() => setViewMode(viewMode === 'grid' ? 'list' : 'grid')}
        viewMode={viewMode}
        onSortChange={setSort}
      />

      <NewList items={items} viewMode={viewMode} />
    </div>
  );
};
