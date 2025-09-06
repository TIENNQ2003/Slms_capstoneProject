import { CheckOutlined } from '@ant-design/icons';
import React from 'react';
import './PricingPackage.css';
import { useNavigate } from 'react-router-dom';

const PricingPackages = () => {
  const navigate = useNavigate();

  const basicFeatures = [
    'Giới hạn theo dõi đối tượng',
    'Cập nhật thảo luận, kênh và sắc thái Khách hàng',
    'Theo dõi diễn biến thị phần thảo luận của các đối tượng',
    'Nắm bắt thông tin nhanh cảm đối với các nền tảng',
  ];

  const premiumFeatures = [
    'Không giới hạn thu thập dữ liệu qua các nền tảng',
    'Nắm bắt chính xác insight và nỗi đau Khách hàng',
    'Phân tích các yếu tố thành công, rào cản của hoạt động truyền thông',
    'Tư vấn theo diễn biến dữ liệu và kết quả báo cáo do lượng thực tế',
    'Dashboard hiển thị tức thời các chỉ số về các dữ liệu thu thập',
  ];

  return (
    <div className="pricing-container">
      <div className="pricing-wrapper">
        {/* Gói Cơ Bản */}
        <div className="package-card">
          <div className="package-header">
            <h3 className="package-title">GÓI CƠ BẢN</h3>
            <p className="package-subtitle">Bị giới hạn theo dõi đối tượng</p>
          </div>

          <div className="package-features">
            {basicFeatures.map((feature, index) => (
              <div key={index} className="feature-item">
                <div className="feature-icon">
                  <CheckOutlined style={{ fontSize: '12px', color: 'white' }} />
                </div>
                <span className="feature-text">{feature}</span>
              </div>
            ))}
          </div>

          <div className="package-price">
            <div className="package-price-main">
              Miễn phí
              {/* <span className="package-price-sub">/Tháng</span> */}
            </div>
          </div>

          <button
            className="package-button"
            onClick={() => navigate('/contact-us')}
          >
            XEM THÊM
          </button>
        </div>

        {/* Gói Nâng Cao */}
        <div className="package-card premium-card">
          <div className="popular-badge">Phổ biến nhất</div>
          <div className="package-header">
            <h3 className="package-title premium-title">GÓI TRẢ PHÍ</h3>
            <p className="package-subtitle premium-subtitle">
              Thông tin chi tiết về dữ liệu và đối tượng
            </p>
          </div>

          <div className="package-features">
            {premiumFeatures.map((feature, index) => (
              <div key={index} className="feature-item">
                <div className="feature-icon">
                  <CheckOutlined style={{ fontSize: '12px', color: 'white' }} />
                </div>
                <span className="feature-text premium-feature-text">
                  {feature}
                </span>
              </div>
            ))}
          </div>

          <div className="package-price">
            <div className="package-price-main premium-price-main">
              Tính phí theo nhu cầu sử dụng
              {/* <span className="package-price-sub premium-price-sub">
                /Tháng
              </span> */}
            </div>
          </div>

          <button
            className="package-button premium-button"
            onClick={() => navigate('/contact-us')}
          >
            XEM THÊM
          </button>
        </div>
      </div>
    </div>
  );
};

export default PricingPackages;
