import { useRouteError } from 'react-router-dom';
import { Result, Typography } from 'antd';
import { BackBtn, RefreshBtn } from '../../components';
import excelIllustration from '../../assets/10191042.jpg';

const { Paragraph, Text } = Typography;

type Error = unknown | any;

export const ErrorPage = () => {
  const error: Error = useRouteError();
  console.error(error);

  return (
    <Result
      status="error"
      title="Oops!"
      subTitle="Rất xin lỗi, đã có vấn đề xảy ra khi tải trang web!"
      style={{ fontWeight: 700 }}
      icon={
        <img src={excelIllustration} alt="Lỗi ảnh" style={{ width: 200 }} />
      }
      extra={[
        <BackBtn type="primary" key="back" />,
        <RefreshBtn key="refresh" />,
      ]}
    >
      <div className="desc">
        <Paragraph style={{ textAlign: 'center' }}>
          <Text
            strong
            style={{
              fontSize: 16,
              textAlign: 'center',
            }}
          >
            Trang bạn đang cố gắng truy cập đang xảy ra vấn đề! Hãy thử tải lại
            trang.
          </Text>
        </Paragraph>
        <Paragraph style={{ textAlign: 'center' }} copyable>
          {error?.statusText || error?.message}
        </Paragraph>
      </div>
    </Result>
  );
};
