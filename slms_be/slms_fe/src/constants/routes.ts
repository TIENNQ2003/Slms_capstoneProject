// import { storage } from 'redux-persist/lib/storage';
function path(root: string, sublink: string) {
  return `${root}${sublink}`;
}

// Core routes
const ROOTS_LANDING = '/';

const ROOTS_DASHBOARD = '/dashboards';

const ROOTS_SOCIAL_COLLECT = '/social-collect';

const ROOTS_PRICING = '/pricing';

const ROOTS_REPORT_API = '/report-api';

const ROOTS_CORPORATE = '/corporate';

const ROOTS_PROFILE = '/user-profile';

const ROOTS_MANAGEMENT = '/admin';

const ROOTS_ACCOUNT = '/account';

const ROOTS_AUTH = '/auth';

const ROOTS_ERRORS = '/errors';

const ROOTS_ABOUT = '/posts';

const ROOTS_DATA_STORAGE = '/data-storage';

const ROOTS_MANAGE_CRAWL_DATA = '/crawl-data';

const ROOTS_WALLET = '/wallet';

const ROOT_REPORT = '/report';

const ROOT_SUPPORT = '/support';

const ROOT_SUCCESS_SUPPORT = '/success-support';

const ROOTS_PRIVACY = '/privacy';

const ROOTS_OBJECT_COLLECT = '/object-collect';

const ROOTS_TOPIC = '/topics';

const ROOTS_CONSULTATION = '/register-for-consultation';

const ROOTS_CONSULTATION_SUCCESS = '/send-form-css';

const ROOTS_CONTACT = '/contact-us';

const ROOTS_TECHNICAL_SUPPORT = '/technical-support';

const ROOTS_SETTING = '/setting';

// const ROOTS_ADMIN_PROFILE = '/admin-profile';

// Landing page routes
export const PATH_LANDING = {
  root: ROOTS_LANDING,
  homepage: '/homepage',
  pricing: '/pricing',
  about: '/posts',
  contact: '/contact',
};

export const PATH_SETTING = {
  root: ROOTS_SETTING,
};

// export const PATH_ADMIN_PROFILE = {
//   root: ROOTS_ADMIN_PROFILE,
// }

export const PATH_DATA_STORAGE = {
  root: ROOTS_DATA_STORAGE,
};

export const PATH_CONTACT = {
  root: ROOTS_CONTACT,
};

export const PATH_CONSULTATION_SUCCESS = {
  root: ROOTS_CONSULTATION_SUCCESS,
};

export const PATH_CONSULTATION = {
  root: ROOTS_CONSULTATION,
};

export const PATH_SUCCESS_SUPPORT = {
  root: ROOT_SUCCESS_SUPPORT,
};

// Dashboard routes (actually used)
export const PATH_DASHBOARD = {
  root: ROOTS_DASHBOARD,
  default: path(ROOTS_DASHBOARD, '/default'),
  summaryReports: path(ROOTS_DASHBOARD, '/summary-report'),
  analysis: path(ROOTS_DASHBOARD, '/analysis'),
  articleNuance: path(ROOTS_DASHBOARD, '/article-nuance'),
  rank: path(ROOTS_DASHBOARD, '/rank'),
  social: path(ROOTS_DASHBOARD, '/social'),
  mention: path(ROOTS_DASHBOARD, '/mention'),
  logistics: path(ROOTS_DASHBOARD, '/logistics'),
};

export const PATH_ROOT_TOPIC = {
  root: ROOTS_TOPIC,
};

// Social collect routes
export const PATH_SOCIAL_COLLECT = {
  root: ROOTS_SOCIAL_COLLECT,
  topic: path(ROOTS_SOCIAL_COLLECT, '/topic'),
};

// Object collect routes
export const PATH_OBJECT_COLLECT = {
  root: ROOTS_OBJECT_COLLECT,
};

// Support routes
export const PATH_SUPPORT = {
  root: ROOT_SUPPORT,
};

// Privacy routes
export const PATH_PRIVACY = {
  root: ROOTS_PRIVACY,
};

// Data management routes
export const PATH_MANAGE_CRAWL_DATA = {
  root: ROOTS_MANAGE_CRAWL_DATA,
};

// Pricing routes
export const PATH_PRICING = {
  root: ROOTS_PRICING,
};
export const PATH_API_REPORT = {
  root: ROOTS_REPORT_API,
};

// Wallet routes
export const PATH_WALLET = {
  root: ROOTS_WALLET,
  checkoutSuccess: path(ROOTS_WALLET, '/checkout/success'),
};

// Corporate routes (actually used)
export const PATH_CORPORATE = {
  root: ROOTS_CORPORATE,
  about: path(ROOTS_CORPORATE, '/about'),
  team: path(ROOTS_CORPORATE, '/team'),
  contact: path(ROOTS_CORPORATE, '/contact'),
  license: path(ROOTS_CORPORATE, '/license'),
};

// User profile routes (actually used)
export const PATH_USER_PROFILE = {
  root: ROOTS_PROFILE,
  details: path(ROOTS_PROFILE, '/details'),
  preferences: path(ROOTS_PROFILE, '/preferences'),
  security: path(ROOTS_PROFILE, '/security'),
  actions: path(ROOTS_PROFILE, '/actions'),
};

// Report routes
export const PATH_REPORT = {
  root: ROOT_REPORT,
  email: path(ROOT_REPORT, '/send-email'),
  pdf: path(ROOT_REPORT, '/export-pdf'),
  excel: path(ROOT_REPORT, '/export-excel'),
};

// Admin management routes (actually used)
export const PATH_MANAGEMENT = {
  root: ROOTS_MANAGEMENT,
  revenue: path(ROOTS_MANAGEMENT, '/revenue'),
  systemCost: path(ROOTS_MANAGEMENT, '/systemCost'),
  users: path(ROOTS_MANAGEMENT, '/users-management'),
  api: path(ROOTS_MANAGEMENT, '/report-api'),
  pricing: path(ROOTS_MANAGEMENT, '/pricing'),
  setting: path(ROOTS_MANAGEMENT, '/setting'),
  consultations: path(ROOTS_MANAGEMENT, '/consultations'),
  technicalSupport: path(ROOTS_MANAGEMENT, '/technical-support'),
  storage: path(ROOTS_MANAGEMENT, '/storage-management'),
  adminProfile: path(ROOTS_MANAGEMENT, '/admin-profile'),
};

// Account routes
export const PATH_ACCOUNT = {
  root: ROOTS_ACCOUNT,
  settings: path(ROOTS_ACCOUNT, '/settings'),
  security: path(ROOTS_ACCOUNT, '/security'),
  activity: path(ROOTS_ACCOUNT, '/activity'),
  billing: path(ROOTS_ACCOUNT, '/billing'),
  statements: path(ROOTS_ACCOUNT, '/statements'),
  referral: path(ROOTS_ACCOUNT, '/referral'),
  api: path(ROOTS_ACCOUNT, '/api-keys'),
  logs: path(ROOTS_ACCOUNT, '/logs'),
};

// Auth routes (actually used)
export const PATH_AUTH = {
  root: ROOTS_AUTH,
  signin: path(ROOTS_AUTH, '/signin'),
  signup: path(ROOTS_AUTH, '/signup'),
  passwordReset: path(ROOTS_AUTH, '/password-reset'),
  accountDelete: path(ROOTS_AUTH, '/account-delete'),
};

// Error routes (actually used)
export const PATH_ERROR = {
  root: ROOTS_ERRORS,
  error400: path(ROOTS_ERRORS, '/400'),
  error403: path(ROOTS_ERRORS, '/403'),
  error404: path(ROOTS_ERRORS, '/404'),
  error500: path(ROOTS_ERRORS, '/500'),
  error503: path(ROOTS_ERRORS, '/503'),
};

// Posts/About routes
export const PATH_ABOUT = {
  root: ROOTS_ABOUT,
};

// External links - keep separate for clarity
export const PATH_EXTERNAL = {
  docs: {
    help: 'https://github.com/design-sparx/antd-multipurpose-dashboard/blob/main/README.md',
    components: 'https://6546507b657a74164abf2db6-oniqlpqtfs.chromatic.com/',
  },
  github: {
    org: 'https://github.com/design-sparx',
    personal: 'https://github.com/kelvink96',
    repo: 'https://github.com/design-sparx/antd-multipurpose-dashboard',
  },
  socials: {
    behance: 'https://www.behance.net/kelvink96',
    dribbble: 'https://dribbble.com/kelvink96',
    facebook: 'https://www.facebook.com/kelvinkk96',
    instagram: 'https://www.instagram.com/kelvink_96/',
    linkedin: 'https://www.linkedin.com/in/kelvink96/',
    youtube: 'https://twitter.com/kelvink_96',
  },
};
