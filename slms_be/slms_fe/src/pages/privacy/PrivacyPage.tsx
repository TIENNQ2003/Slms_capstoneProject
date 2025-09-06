import React from 'react';
import { Typography, Card } from 'antd';
import privacyImage from '../../assets/privacy/privacy_img.jpg';
import './PrivacyPage.css';

const { Title, Paragraph } = Typography;

const PrivacyPolicyPage: React.FC = () => {
  return (
    <div className="privacy-container">
      <Card className="privacy-card" bodyStyle={{ padding: 32 }}>
        <img
          src={privacyImage}
          alt="Privacy Illustration"
          className="privacy-image"
        />

        <Title level={2} className="privacy-title">
          Chính sách bảo mật & quyền riêng tư
        </Title>

        <div className="privacy-content">
          <Paragraph className="privacy-intro">
            Chúng tôi cam kết bảo vệ quyền riêng tư của bạn. Chính sách này mô
            tả cách chúng tôi thu thập, sử dụng và bảo vệ thông tin cá nhân của
            bạn khi bạn sử dụng hệ thống thu thập dữ liệu của chúng tôi.
          </Paragraph>

          <Paragraph className="last-updated">
            <strong>Cập nhật lần cuối:</strong>{' '}
            {new Date().toLocaleDateString('vi-VN')}
          </Paragraph>

          <div className="privacy-section">
            <Title level={3} className="section-title">
              1. Thu thập thông tin
            </Title>
            <Paragraph>
              Chúng tôi thu thập thông tin từ bạn khi bạn đăng ký tài khoản, sử
              dụng dịch vụ, hoặc liên hệ với chúng tôi. Thông tin có thể bao
              gồm:
            </Paragraph>
            <ul className="privacy-list">
              <li>Thông tin cá nhân: Họ tên, địa chỉ email, số điện thoại</li>
              <li>Thông tin tài khoản: Tên đăng nhập, mật khẩu được mã hóa</li>
              <li>
                Thông tin sử dụng: Lịch sử truy cập, tương tác với hệ thống
              </li>
              <li>
                Thông tin kỹ thuật: Địa chỉ IP, loại thiết bị, trình duyệt
              </li>
              <li>
                Cookies và công nghệ tương tự để cải thiện trải nghiệm người
                dùng
              </li>
            </ul>
          </div>

          <div className="privacy-section">
            <Title level={3} className="section-title">
              2. Sử dụng thông tin
            </Title>
            <Paragraph>
              Thông tin thu thập được sử dụng cho các mục đích sau:
            </Paragraph>
            <ul className="privacy-list">
              <li>Cung cấp và duy trì dịch vụ của chúng tôi</li>
              <li>Xử lý các yêu cầu và giao dịch của bạn</li>
              <li>Gửi thông báo quan trọng về tài khoản và dịch vụ</li>
              <li>Cải thiện chất lượng dịch vụ và trải nghiệm người dùng</li>
              <li>Phân tích xu hướng sử dụng và tối ưu hóa hiệu suất</li>
              <li>
                Phát hiện và ngăn chặn gian lận, spam hoặc hoạt động bất hợp
                pháp
              </li>
              <li>Tuân thủ các yêu cầu pháp lý và quy định</li>
            </ul>
          </div>

          <div className="privacy-section">
            <Title level={3} className="section-title">
              3. Chia sẻ thông tin
            </Title>
            <Paragraph>
              Chúng tôi không bán, cho thuê hoặc trao đổi thông tin cá nhân của
              bạn cho bên thứ ba. Thông tin chỉ được chia sẻ trong các trường
              hợp sau:
            </Paragraph>
            <ul className="privacy-list">
              <li>Với sự đồng ý rõ ràng của bạn</li>
              <li>
                Với các nhà cung cấp dịch vụ đáng tin cậy hỗ trợ hoạt động của
                chúng tôi
              </li>
              <li>Khi được yêu cầu bởi pháp luật hoặc cơ quan có thẩm quyền</li>
              <li>
                Để bảo vệ quyền lợi hợp pháp của chúng tôi và người dùng khác
              </li>
              <li>
                Trong trường hợp sáp nhập, mua lại hoặc chuyển giao tài sản
              </li>
            </ul>
          </div>

          <div className="privacy-section">
            <Title level={3} className="section-title">
              4. Bảo mật thông tin
            </Title>
            <Paragraph>
              Chúng tôi áp dụng các biện pháp bảo mật nghiêm ngặt để bảo vệ
              thông tin của bạn:
            </Paragraph>
            <ul className="privacy-list">
              <li>Mã hóa dữ liệu khi truyền tải và lưu trữ</li>
              <li>Kiểm soát truy cập nghiêm ngặt với xác thực đa yếu tố</li>
              <li>Giám sát hệ thống liên tục để phát hiện xâm nhập</li>
              <li>Sao lưu dữ liệu định kỳ và kế hoạch khôi phục thảm họa</li>
              <li>Đào tạo nhân viên về bảo mật thông tin và quyền riêng tư</li>
              <li>Kiểm tra bảo mật định kỳ bởi bên thứ ba độc lập</li>
            </ul>
          </div>

          <div className="privacy-section">
            <Title level={3} className="section-title">
              5. Quyền của người dùng
            </Title>
            <Paragraph>
              Bạn có các quyền sau đối với thông tin cá nhân của mình:
            </Paragraph>
            <ul className="privacy-list">
              <li>
                Quyền truy cập: Yêu cầu xem thông tin cá nhân chúng tôi lưu trữ
              </li>
              <li>
                Quyền chỉnh sửa: Cập nhật hoặc sửa đổi thông tin không chính xác
              </li>
              <li>
                Quyền xóa: Yêu cầu xóa thông tin cá nhân trong một số trường hợp
              </li>
              <li>
                Quyền hạn chế: Giới hạn cách chúng tôi xử lý thông tin của bạn
              </li>
              <li>
                Quyền di chuyển: Yêu cầu chuyển thông tin sang nhà cung cấp khác
              </li>
              <li>Quyền phản đối: Từ chối một số hình thức xử lý thông tin</li>
            </ul>
          </div>

          <div className="privacy-section">
            <Title level={3} className="section-title">
              6. Cookies và công nghệ theo dõi
            </Title>
            <Paragraph>
              Chúng tôi sử dụng cookies và công nghệ tương tự để:
            </Paragraph>
            <ul className="privacy-list">
              <li>Ghi nhớ thông tin đăng nhập và tùy chọn của bạn</li>
              <li>Phân tích cách bạn sử dụng dịch vụ của chúng tôi</li>
              <li>Cá nhân hóa nội dung và quảng cáo</li>
              <li>Cải thiện hiệu suất và bảo mật của website</li>
            </ul>
            <Paragraph>
              Bạn có thể quản lý cookies thông qua cài đặt trình duyệt của mình.
            </Paragraph>
          </div>

          <div className="privacy-section">
            <Title level={3} className="section-title">
              7. Lưu trữ dữ liệu
            </Title>
            <Paragraph>Chúng tôi lưu trữ thông tin cá nhân của bạn:</Paragraph>
            <ul className="privacy-list">
              <li>
                Chỉ trong thời gian cần thiết để thực hiện mục đích đã nêu
              </li>
              <li>Theo yêu cầu của pháp luật về lưu trữ hồ sơ</li>
              <li>Để giải quyết tranh chấp hoặc thực thi các thỏa thuận</li>
              <li>Dữ liệu được xóa an toàn khi không còn cần thiết</li>
            </ul>
          </div>

          <div className="privacy-section">
            <Title level={3} className="section-title">
              8. Chuyển giao dữ liệu quốc tế
            </Title>
            <Paragraph>
              Trong một số trường hợp, thông tin của bạn có thể được chuyển giao
              ra nước ngoài. Chúng tôi đảm bảo rằng:
            </Paragraph>
            <ul className="privacy-list">
              <li>Quốc gia đích có mức độ bảo vệ dữ liệu tương đương</li>
              <li>Có các biện pháp bảo vệ phù hợp được áp dụng</li>
              <li>Tuân thủ các quy định về chuyển giao dữ liệu</li>
            </ul>
          </div>

          <div className="privacy-section">
            <Title level={3} className="section-title">
              9. Quyền riêng tư của trẻ em
            </Title>
            <Paragraph>
              Dịch vụ của chúng tôi không nhắm đến trẻ em dưới 13 tuổi. Chúng
              tôi không cố ý thu thập thông tin cá nhân từ trẻ em dưới 13 tuổi.
              Nếu chúng tôi phát hiện đã thu thập thông tin như vậy, chúng tôi
              sẽ xóa ngay lập tức.
            </Paragraph>
          </div>

          <div className="privacy-section">
            <Title level={3} className="section-title">
              10. Thay đổi chính sách
            </Title>
            <Paragraph>
              Chúng tôi có thể cập nhật chính sách này theo thời gian. Khi có
              thay đổi quan trọng, chúng tôi sẽ thông báo bằng cách:
            </Paragraph>
            <ul className="privacy-list">
              <li>Đăng thông báo trên website</li>
              <li>Gửi email thông báo đến địa chỉ email đã đăng ký</li>
              <li>Hiển thị thông báo trong ứng dụng</li>
            </ul>
          </div>

          <div className="privacy-section">
            <Title level={3} className="section-title">
              11. Liên hệ
            </Title>
            <Paragraph>
              Nếu bạn có bất kỳ câu hỏi hoặc yêu cầu nào về chính sách quyền
              riêng tư, vui lòng liên hệ với chúng tôi qua:
            </Paragraph>
            <ul className="privacy-list">
              <li>Email: slmssystem@gmail.com</li>
              <li>Điện thoại: (84) 964-899-003</li>
              <li>Địa chỉ: Đại học FPT, Hà Nội</li>
              <li>Form liên hệ trên website</li>
            </ul>
          </div>

          <div className="privacy-footer">
            <Paragraph>
              Bằng cách sử dụng dịch vụ của chúng tôi, bạn đồng ý với việc thu
              thập và xử lý thông tin cá nhân theo chính sách này.
            </Paragraph>
          </div>
        </div>
      </Card>
    </div>
  );
};

export default PrivacyPolicyPage;
