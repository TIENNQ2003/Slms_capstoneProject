import { message } from 'antd';
import axiosInstance from '../configs/AxiosConfig'; // update path đúng với dự án bạn

export const fetchObjectList = async (
  pageIndex = 1,
  pageSize = 10
): Promise<{
  items: any[];
  pageIndex: number;
  totalCount: number;
}> => {
  try {
    const res = await axiosInstance.get(`/Objects/Listing`, {
      params: {
        pageIndex,
        pageSize,
      },
    });

    return {
      items: res.data.items || [],
      pageIndex: res.data.pageIndex || 1,
      totalCount: res.data.totalCount || 0,
    };
  } catch (error) {
    message.error('Lỗi khi lấy dữ liệu danh sách đối tượng');
    return {
      items: [],
      pageIndex: 1,
      totalCount: 0,
    };
  }
};
