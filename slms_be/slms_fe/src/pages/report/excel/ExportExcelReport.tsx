import { Button, Modal, Typography } from 'antd';
import React from 'react';
import excelIllustration from '../../../assets/10191042.jpg'; // Bạn dùng ảnh phù hợp

const { Title, Text } = Typography;

interface Props {
  open: boolean;
  onCancel: () => void;
  onConfirm: () => void;
}

const ExcelExportModal: React.FC<Props> = ({ open, onCancel, onConfirm }) => {
  return (
    <Modal open={open} onCancel={onCancel} footer={null} centered width={500}>
      <div style={{ textAlign: 'center', padding: '1rem' }}>
        <img
          src={excelIllustration}
          alt="Excel Export"
          style={{ width: 200, marginBottom: 10 }}
        />
        <Title level={4}>BÁO CÁO DỮ LIỆU BẰNG EXCEL</Title>
        <Text>
          Quyền truy cập vào một số dữ liệu có thể bị hạn chế do chính sách dịch
          vụ của chúng tôi. Nếu có thắc mắc, vui lòng{' '}
          <a href="/support" style={{ color: '#166fe5' }}>
            liên hệ với đội ngũ Chăm sóc khách hàng.
          </a>
        </Text>
        <div style={{ marginTop: 20 }}>
          <Button
            type="primary"
            style={{ backgroundColor: '#166fe5', borderColor: '#00b38f' }}
            onClick={onConfirm}
          >
            Tải xuống
          </Button>
        </div>
      </div>
    </Modal>
  );
};

export default ExcelExportModal;
