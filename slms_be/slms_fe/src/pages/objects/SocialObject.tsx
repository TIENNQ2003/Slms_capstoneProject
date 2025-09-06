import { UserOutlined } from '@ant-design/icons';
import { Card, Flex, message, Typography } from 'antd';
import GetListObjectTable from '../../components/Object/GetListObject';
import { useEffect, useRef, useState } from 'react';
import { HeaderBarObjectList } from '../../components/Object/HeaderBarObjectList';
import AddObjectForm from '../../components/Object/CreateObject';
import { fetchObjectList } from '../../helper/Object';

export const SocialObject = () => {
  const [isModelOpen, setIsModalOpen] = useState(false);

  const [totalItems, setTotalItems] = useState<number>(0);
  const tableRef = useRef<{ refresh: () => void }>(null);

  const [data, setData] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);
  const [pagination, setPagination] = useState({
    current: 1,
    pageSize: 10,
    total: 0,
  });

  const [objectList, setObjectList] = useState<any[]>([]);

  const loadData = async (pageIndex = 1, pageSize = 10) => {
    setLoading(true);
    const result = await fetchObjectList(pageIndex, pageSize);
    setData(result.items);
    setPagination({
      current: result.pageIndex,
      pageSize,
      total: result.totalCount,
    });
    setLoading(false);
  };

  useEffect(() => {
    loadData();
  }, []);

  const handleAddNewClick = () => {
    setIsModalOpen(true);
  };

  const handleCancel = () => {
    setIsModalOpen(false);
  };

  const handleSave = (values) => {
    message.success('Đã lưu thành công');

    setIsModalOpen(false);

    if (tableRef.current) {
      tableRef.current.refresh();
    }
  };

  const handleSaveAndContinue = (values) => {
    message.success('Lưu và tiếp tục thành công');

    if (tableRef.current) {
      tableRef.current.refresh();
    }
    // Giữ form mở để thêm mới tiếp
  };

  const handleSuccess = () => {
    setIsModalOpen(false);
    if (tableRef.current) {
      tableRef.current.refresh();
    }
  };

  return (
    <div>
      <Flex vertical gap="middle">
        <Card>
          <Typography.Title level={3}>
            <UserOutlined /> Nguồn thu thập
          </Typography.Title>

          <HeaderBarObjectList
            total={totalItems}
            onAddNew={handleAddNewClick}
            // onRefresh={() => loadData(pagination.current, pagination.pageSize)}
            tableRef={tableRef}
          />
          <GetListObjectTable
            ref={tableRef}
            onTotalChange={(total: number) => setTotalItems(total)}
            onDataChange={(data) => setObjectList(data)}
          />
        </Card>

        <AddObjectForm
          visible={isModelOpen}
          onCancel={handleCancel}
          onSave={handleSave}
          onSaveAndContinue={handleSaveAndContinue}
          onSuccess={handleSuccess}
        />
      </Flex>
    </div>
  );
};
