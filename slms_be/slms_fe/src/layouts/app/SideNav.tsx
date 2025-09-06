import React, { useEffect, useRef, useState } from 'react';
import {
  ConfigProvider,
  Layout,
  Menu,
  MenuProps,
  notification,
  SiderProps,
} from 'antd';
import {
  AndroidOutlined,
  BarChartOutlined,
  ContainerOutlined,
  DashboardOutlined,
  DatabaseOutlined,
  FileTextOutlined,
  HddFilled,
  ReconciliationOutlined,
  RobotOutlined,
  SettingOutlined,
  UserOutlined,
} from '@ant-design/icons';
import { Link, useLocation, useNavigate } from 'react-router-dom';
import TroubleshootIcon from '@mui/icons-material/Troubleshoot';
import SentimentVerySatisfiedIcon from '@mui/icons-material/SentimentVerySatisfied';
import StarIcon from '@mui/icons-material/Star';
import PictureAsPdfOutlinedIcon from '@mui/icons-material/PictureAsPdfOutlined';
import EmailOutlinedIcon from '@mui/icons-material/EmailOutlined';
import SupportAgentOutlinedIcon from '@mui/icons-material/SupportAgentOutlined';

import { Logo } from '../../components';
import ExcelExportModal from '../../pages/report/excel/ExportExcelReport.tsx';
import axiosInstance from '../../configs/AxiosConfig.ts';
import './SideNav.css';

import {
  PATH_ABOUT,
  PATH_DASHBOARD,
  PATH_LANDING,
  PATH_USER_PROFILE,
} from '../../constants';
import {
  PATH_MANAGE_CRAWL_DATA,
  PATH_MANAGEMENT,
  PATH_OBJECT_COLLECT,
  PATH_PRIVACY,
  PATH_REPORT,
  PATH_ROOT_TOPIC,
  // PATH_SOCIAL_COLLECT,
  PATH_SUPPORT,
} from '../../constants/routes.ts';
import SecurityOutlinedIcon from '@mui/icons-material/SecurityOutlined';
import SourceOutlinedIcon from '@mui/icons-material/SourceOutlined';
import DataStorageModal from '../../pages/settings/dataStorage/DataStorage.tsx';
import { isTokenValid } from '../../helper/Auth.ts';

const { Sider } = Layout;

type MenuItem = Required<MenuProps>['items'][number];

const getItem = (
  label: React.ReactNode,
  key: React.Key,
  icon?: React.ReactNode,
  children?: MenuItem[],
  type?: 'group'
): MenuItem => {
  return { key, icon, children, label, type } as MenuItem;
};

// Shared menus for all users
const getCommonMenus = (): MenuItem[] => [];
// Admin only menus
const getAdminMenus = (): MenuItem[] => [
  getItem('Quản lý', 'management', null, [], 'group'),
  getItem(
    <div>
      <ReconciliationOutlined style={{ fontSize: 15, marginRight: 5 }} />
      <Link to={PATH_MANAGEMENT.users}>Quản lý người dùng</Link>
    </div>,
    'users-management'
  ),
  getItem(
    <Link to={PATH_MANAGEMENT.api}>
      <HddFilled style={{ marginRight: 8, fontSize: 14 }} />
      Quản lý API
    </Link>,
    'report'
  ),
  getItem(
    <div>
      <AndroidOutlined style={{ fontSize: 15, marginRight: 5 }} />
      <Link to={PATH_MANAGEMENT.technicalSupport}>
        {' '}
        Quản lý hỗ trợ kỹ thuật
      </Link>
    </div>,
    'technical-support'
  ),
  getItem(
    <div>
      <DatabaseOutlined style={{ fontSize: 15, marginRight: 5 }} />
      <Link to={PATH_MANAGEMENT.storage}> Quản lý lưu trữ dữ liệu</Link>
    </div>,
    'storage-management'
  ),
  getItem(
    <div>
      <UserOutlined style={{ fontSize: 15, marginRight: 5 }} />
      <Link to={PATH_MANAGEMENT.adminProfile}> Thông tin cá nhân</Link>
    </div>,
    'admin-profile'
  ),
];

// User only menus
const getUserMenus = (): MenuItem[] => [
  getItem('Tổng quan', 'dashboards', <DashboardOutlined />, [
    getItem(
      <Link to={PATH_DASHBOARD.default} className="custom-menu-item">
        <BarChartOutlined style={{ fontSize: 13, marginRight: 1 }} />
        Thống kê tổng quan
      </Link>,
      'default'
    ),
    getItem(
      <Link to={PATH_DASHBOARD.summaryReports} className="custom-menu-item">
        <FileTextOutlined style={{ fontSize: 13, marginRight: 1 }} />
        Báo cáo tổng hợp
      </Link>,
      'summary-report'
    ),
    getItem(
      <Link to={PATH_DASHBOARD.analysis} className="custom-menu-item">
        <TroubleshootIcon style={{ fontSize: 13, marginRight: 1 }} />
        Phân tích chuyên sâu
      </Link>,
      'analysis'
    ),
    getItem(
      <Link to={PATH_DASHBOARD.articleNuance} className="custom-menu-item">
        <SentimentVerySatisfiedIcon style={{ fontSize: 13, marginRight: 1 }} />
        Sắc thái bài viết
      </Link>,
      'article-nuance'
    ),
    getItem(
      <Link to={PATH_DASHBOARD.rank} className="custom-menu-item">
        <StarIcon style={{ fontSize: 15, marginRight: 1 }} />
        Bảng xếp hạng
      </Link>,
      'rank'
    ),
  ]),
  getItem(
    <Link to={PATH_OBJECT_COLLECT.root}>
      <SourceOutlinedIcon style={{ fontSize: 15, marginRight: 8 }} />
      Nguồn thu thập
    </Link>,
    'object-collect'
  ),
  getItem(
    <Link to={PATH_ABOUT.root}>
      <ContainerOutlined style={{ marginRight: 8 }} />
      Quản lý tin bài
    </Link>,
    'posts'
  ),
  getItem(
    <Link to={PATH_ROOT_TOPIC.root}>
      <FileTextOutlined style={{ marginRight: 8 }} />
      Quản lý chuyên đề
    </Link>,
    'topics'
  ),
  getItem(
    <Link to={PATH_MANAGE_CRAWL_DATA.root}>
      <RobotOutlined style={{ marginRight: 8 }} />
      Quản lý thu thập dữ liệu
    </Link>,
    'crawl-data'
  ),
  getItem('Báo cáo', 'reports', null, [], 'group'),
  getItem(
    <Link to={PATH_REPORT.email} className="custom-menu-item">
      <EmailOutlinedIcon style={{ fontSize: 15, marginRight: 5 }} />
      Báo cáo qua Email
    </Link>,
    'send-email'
  ),
  getItem(
    <Link to={PATH_REPORT.pdf} className="custom-menu-item">
      <PictureAsPdfOutlinedIcon style={{ fontSize: 16, marginRight: 5 }} />
      Xuất PDF
    </Link>,
    'export-pdf'
  ),
  getItem('Trợ giúp', 'help', null, [], 'group'),
  getItem('Thông tin cá nhân', 'user-profile', <UserOutlined />, [
    getItem(
      <Link to={PATH_USER_PROFILE.details}>Quản lý thông tin</Link>,
      'details'
    ),
    getItem(
      <Link to={PATH_USER_PROFILE.preferences}>Đổi mật khẩu</Link>,
      'preferences'
    ),
  ]),

  getItem(
    <Link to={PATH_PRIVACY.root}>
      <SecurityOutlinedIcon style={{ marginRight: 5, fontSize: 13 }} />
      Điều khoản và chính sách
    </Link>,
    'privacy'
  ),
  getItem(
    <Link to={PATH_SUPPORT.root}>
      <SupportAgentOutlinedIcon style={{ marginRight: 5, fontSize: 14 }} />
      Báo cáo hỗ trợ
    </Link>,
    'support'
  ),
  getItem(
    <span className="custom-menu-item">
      <SettingOutlined style={{ fontSize: 13, marginRight: 3 }} />
      Cài đặt
    </span>,
    'setting'
  ),
  // getItem(
  //   <Link to={PATH_WALLET.root}>
  //     <AccountBalanceWalletSharpIcon style={{ marginRight: 8, fontSize: 15 }} />
  //     Ví của tôi
  //   </Link>,
  //   'wallet'
  // ),
];

// Combine menu items
const getMenuItems = (isAdmin: boolean): MenuProps['items'] => {
  return [...getCommonMenus(), ...(isAdmin ? getAdminMenus() : getUserMenus())];
};

const rootSubmenuKeys = ['dashboards', 'corporate', 'user-profile'];

const SideNav = ({ ...others }: SiderProps) => {
  const nodeRef = useRef(null);
  const { pathname } = useLocation();
  const [openKeys, setOpenKeys] = useState<string[]>(['']);
  const [current, setCurrent] = useState('');
  // const [isAdmin, setIsAdmin] = useState(false);

  const [isAdmin, setIsAdmin] = useState(() => {
    return localStorage.getItem('isAdmin') === '1';
  });

  const [isModalVisible, setIsModalVisible] = useState(false);

  const [isModalSettingVisible, setIsModalSettingVisible] = useState(false);

  const handleDownload = () => {
    console.log('Download Excel');
    setIsModalVisible(false);
  };

  const onClick: MenuProps['onClick'] = (e) => {
    const token = localStorage.getItem('accessToken');

    if (!isTokenValid(token)) {
      localStorage.removeItem('accessToken');
      notification.warning({
        message: 'Phiên đăng nhập đã hết hạn',
        description:
          'Bạn đã đăng xuất hoặc token đã hết hạn, vui lòng đăng nhập lại.',
      });
      window.location.href = '/auth/signin';
      return;
    }

    if (e.key === 'export-excel') {
      setIsModalVisible(true);
    } else {
      setCurrent(e.key.toString());
    }
    if (e.key === 'setting') {
      setIsModalSettingVisible(true);
    } else {
      setCurrent(e.key.toString());
    }
  };

  const onOpenChange: MenuProps['onOpenChange'] = (keys) => {
    const latestOpenKey = keys.find((key) => openKeys.indexOf(key) === -1);
    if (latestOpenKey && rootSubmenuKeys.indexOf(latestOpenKey!) === -1) {
      setOpenKeys(keys);
    } else {
      setOpenKeys(latestOpenKey ? [latestOpenKey] : []);
    }
  };

  useEffect(() => {
    // mapping url với key cha
    if (pathname.includes('/user-profile')) {
      setOpenKeys(['user-profile']);
      if (pathname.includes('preferences')) setCurrent('preferences');
      else setCurrent('details');
    } else if (pathname.includes('/pricing')) {
      setOpenKeys(['api']);
      setCurrent('pricing');
    } else if (pathname.includes('/report')) {
      setOpenKeys(['api']);
      setCurrent('report');
    } else {
      // fallback cho các menu khác
      const paths = pathname.split('/');
      setOpenKeys([paths[1]]);
      setCurrent(paths[paths.length - 1]);
    }
  }, [pathname]);

  useEffect(() => {
    const fetchProfile = async () => {
      try {
        const res = await axiosInstance.get('/auth/profile');

        const admin = res.data.data.isAdmin;

        setIsAdmin(admin);

        localStorage.setItem('isAdmin', admin ? '1' : '0');
        // setIsAdmin(res.data.data.isAdmin);
      } catch (err) {
        console.error(err);
      }
    };
    fetchProfile();
  }, []);

  return (
    <>
      <Sider
        ref={nodeRef}
        breakpoint="lg"
        collapsedWidth="0"
        {...others}
        width={235}
        style={{
          height: '100vh',
          position: 'fixed',
          left: 0,
          top: 0,
          bottom: 0,
          zIndex: 1000,
          overflow: 'auto',
          background: 'white',
        }}
      >
        <Logo
          color="blue"
          asLink
          href={PATH_LANDING.root}
          justify="center"
          gap="small"
          imgSize={{ h: 28, w: 28 }}
          style={{ padding: '1rem 0' }}
        />
        <ConfigProvider>
          <Menu
            mode="inline"
            items={getMenuItems(isAdmin)}
            onClick={onClick}
            openKeys={openKeys}
            onOpenChange={onOpenChange}
            selectedKeys={[current]}
            style={{ border: 'none' }}
          />
        </ConfigProvider>
      </Sider>
      <ExcelExportModal
        open={isModalVisible}
        onCancel={() => setIsModalVisible(false)}
        onConfirm={handleDownload}
      />
      <DataStorageModal
        open={isModalSettingVisible}
        onCancel={() => setIsModalSettingVisible(false)}
      />
    </>
  );
};

export default SideNav;
