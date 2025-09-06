import axiosInstance from '../../configs/AxiosConfig';

export const exportPdfReport = async (htmlContent: string): Promise<Blob> => {
  const response = await axiosInstance.post(
    '/Report/export-pdf',
    { HtmlContent: htmlContent },
    { responseType: 'blob' } // nhận về file PDF dạng blob
  );
  return response.data;
};
