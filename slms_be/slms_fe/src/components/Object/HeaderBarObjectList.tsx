import {
  CloudDownloadOutlined,
  CloudUploadOutlined,
  InfoCircleOutlined,
  PlusOutlined,
} from '@ant-design/icons';
import { Button, Flex, message, Modal, Spin, Typography, Upload } from 'antd';
import { useState } from 'react';
import * as XLSX from 'xlsx';
import Papa from 'papaparse';
import axiosInstance from '../../configs/AxiosConfig';
import { ObjectType } from '../../types/object/enum/ObjectPlatform';

interface HeaderBarObjectListProps {
  onAddNew: () => void;
  total: number;
  tableRef: React.RefObject<{ refresh: () => void }>;
}

const platformMap: Record<string, number> = {
  Facebook: 0,
  Tiktok: 1,
  Youtube: 2,
  Website: 3,
};

const objectTypeMap: Record<string, keyof typeof ObjectType> = {
  'Người dùng': 'User',
  Trang: 'Page',
  Nhóm: 'Group',
};

export const HeaderBarObjectList = ({
  onAddNew,
  total,
  tableRef,
}: HeaderBarObjectListProps) => {
  const [isModalVisible, setIsModalVisible] = useState(false);

  const [isImporting, setIsImporting] = useState(false);

  const fetchAllObjects = async (): Promise<any[]> => {
    try {
      const response = await axiosInstance.get('/Objects/Listing', {
        params: {
          pageSize: 1000, // Giá trị đủ lớn để lấy hết
          pageNumber: 1,
        },
      });

      if (response.data?.items) {
        return response.data.items;
      }

      return [];
    } catch (error) {
      message.error('Đã xảy ra lỗi khi tìm nguồn thu thập');
      return [];
    }
  };

  const handleExport = async () => {
    try {
      const allData = await fetchAllObjects();

      const response = await axiosInstance.post(
        '/ExportToExcels/ExportToExcelFile',
        {
          title: 'Danh sách đối tượng',
          listToExport: allData,
          targetType: 0,
        },
        {
          responseType: 'blob',
        }
      );

      if (response.data.statusCode === '400') {
        message.error(response.data.message || 'Có lỗi xảy ra khi xuất tệp tin');
        return;
      }

      const blob = new Blob([response.data], {
        type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet',
      });

      const url = window.URL.createObjectURL(blob);

      const link = document.createElement('a');

      link.href = url;

      link.download = 'Danh_sách_đối_tượng.xlsx';

      link.click();

      window.URL.revokeObjectURL(url);

      message.success('Tạo Excel thành công');
    } catch (error) {
      console.error(error);
      message.error('Đã xảy ra lỗi khi tạo Excel');
    }
  };

  const callImportAPI = async (importData: any[]) => {
    try {
      setIsImporting(true);

      // Transform data từ Excel/CSV thành format API yêu cầu
      const createObjects = importData.map((row: any) => {
        return {
          name: (row.name || row.Name || '').toString().trim(),
          url: (row.url || row.Url || '').toString().trim(),
          objectPlatform:
            platformMap[
            (row.objectPlatform || row.ObjectPlatform || '').toString().trim()
            ] ?? 0,
          type:
            objectTypeMap[(row.type || row.Type || '').toString().trim()] ?? '',
          secObjectId: row.secObjectId || row.SecObjectId || '',
          originId: row.originId || row.OriginId || '',
        };
      });

      const requestData = {
        createObjects, // Đổi thành PascalCase
      };

      const response = await axiosInstance.post(
        '/Objects/ImportExcelObject',
        requestData
      );

      if (response.data.statusCode === '200') {
        message.success(
          `Tạo nguồn thu thập thành công`
        );

        setIsModalVisible(false);

        // setCurrentStep(0);

        tableRef.current?.refresh();

        // return;
      }
      // message.error(response.data.message || 'Import thất bại!');
    } catch (error: any) {
      console.error('Import error:', error);

      if (error.response?.data?.message) {
        message.error(`Đã xảy ra lỗi khi tìm tệp tin`);
      } else {
        message.error('Đã xảy ra lỗi khi tìm tệp tin');
      }
    } finally {
      setIsImporting(false);
    }
  };

  const handleFileUpload = (file: File) => {
    const allowedTypes = [
      'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet', // .xlsx
      'application/vnd.ms-excel', // .xls
      'text/csv', // .csv
    ];

    if (!allowedTypes.includes(file.type)) {
      message.error(
        'Định dạng tệp tin không hỗ trợ'
      );
      return false;
    }

    // CSV: dùng PapaParse
    if (file.type === 'text/csv') {
      Papa.parse(file, {
        header: true,
        skipEmptyLines: true,
        dynamicTyping: true,
        complete: function (results) {
          if (results.errors.length === 0) {
            // Call API thay vì chỉ onImport
            callImportAPI(results.data);
          } else {
            message.error('Định dạng tệp tin không hỗ trợ');
          }
        },
      });
    } else {
      // Excel: dùng XLSX
      const reader = new FileReader();
      reader.onload = (e: ProgressEvent<FileReader>) => {
        try {
          const data = new Uint8Array(e.target?.result as ArrayBuffer);

          const workbook = XLSX.read(data, { type: 'array' });

          const firstSheetName = workbook.SheetNames[0];

          const worksheet = workbook.Sheets[firstSheetName];

          const jsonData = XLSX.utils.sheet_to_json(worksheet, { defval: '' });

          // Call API thay vì chỉ onImport
          callImportAPI(jsonData);
        } catch (error) {
          message.error('Đã xảy ra lỗi khi lấy tệp tin');
        }
      };

      reader.readAsArrayBuffer(file);
    }

    return false;
  };

  const handleShowModal = () => {
    setIsModalVisible(true);
  };

  const handleDownloadTemplate = () => {
    // Link template của bạn
    const templateUrl = '/ObjectList_Template.xlsx';

    const link = document.createElement('a');

    link.href = templateUrl;

    link.download = 'mẫu_file_đối_tượng.xlsx';

    document.body.appendChild(link);

    link.click();

    document.body.removeChild(link);
  };

  return (
    <>
      <Flex justify="space-between" align="center" style={{ marginBottom: 16 }}>
        <Typography.Title level={4}>
          Danh sách ({total} bản ghi){' '}
          <Button
            style={{ marginLeft: 10 }}
            icon={<CloudUploadOutlined />}
            onClick={handleShowModal}
            disabled={isImporting}
          >
            Tải lên
          </Button>
          <Button
            style={{ marginLeft: 15 }}
            onClick={handleExport}
            icon={<CloudDownloadOutlined />}
          >
            Tải về
          </Button>
        </Typography.Title>

        <Flex gap={8}>
          <Button type="primary" icon={<PlusOutlined />} onClick={onAddNew}>
            Thêm mới
          </Button>
        </Flex>
      </Flex>
      <Modal
        title={
          <div style={{ color: '#166fe5', fontSize: '16px', fontWeight: 600 }}>
            <InfoCircleOutlined style={{ marginRight: 8 }} />
            Tải dữ liệu từ tệp tin
          </div>
        }
        open={isModalVisible}
        onCancel={() => setIsModalVisible(false)}
        footer={null}
        width={600}
        centered
        closable={!isImporting}
        maskClosable={!isImporting}
      >
        <Spin spinning={isImporting} tip="Đang xử lý dữ liệu...">
          <div style={{ padding: '16px 0' }}>
            <Typography.Text style={{ display: 'block', marginBottom: 12 }}>
              Chọn tệp tin Excel hoặc CSV chứa dữ liệu đối tượng để tải lên hệ
              thống.
            </Typography.Text>

            <Upload
              beforeUpload={handleFileUpload}
              showUploadList={false}
              accept=".csv,.xlsx,.xls"
              disabled={isImporting}
            >
              <Button
                type="primary"
                icon={<CloudUploadOutlined />}
                disabled={isImporting}
                loading={isImporting}
                style={{
                  backgroundColor: '#166fe5',
                  borderColor: '#166fe5',
                  marginBottom: 16,
                }}
              >
                {isImporting ? 'Đang tải lên...' : 'Tải tệp tin lên'}
              </Button>
            </Upload>

            <Typography.Text
              type="secondary"
              style={{ fontSize: '13px', display: 'block' }}
            >
              <InfoCircleOutlined style={{ marginRight: 4 }} />
              Chỉ chấp nhận tệp tin Excel (.xlsx, .xls) hoặc CSV (.csv)
            </Typography.Text>

            <div style={{ marginTop: 20 }}>
              <Typography.Text
                strong
                style={{ marginBottom: 8, display: 'block' }}
              >
                Bạn chưa có tệp tin mẫu?
              </Typography.Text>
              <Button
                icon={<CloudDownloadOutlined />}
                onClick={handleDownloadTemplate}
                size="small"
              >
                Tải tệp tin mẫu
              </Button>
            </div>
          </div>
        </Spin>
      </Modal>
    </>
  );
};
