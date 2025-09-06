import { CrawlerJob } from './../types/crawler/interface/crawler.interface';
import {
  StatusCrawling,
  StatusCrawlingNumber,
} from '../types/crawler/enum/crawler.enum';

export const getSentimentTagColor = (type: string) => {
  switch (type) {
    case 'Tích cực':
      return 'green';
    case 'Tiêu cực':
      return 'red';
    case 'Trung lập':
      return 'gold';
    default:
      return 'default';
  }
};

export const convertSentiment = (sentiment: string) => {
  switch (sentiment.toLowerCase()) {
    case 'positive':
    case 'Positive':
    case 'Tích cực':
      return 'Tích cực';
    case 'negative':
    case 'Negative':
    case 'Tiêu cực':
      return 'Tiêu cực';
    case 'neutral':
    case 'Trung lập':
      return 'Trung lập';
    case '3':
      return 'Không xác định'; // Trường hợp giá trị không rõ
    default:
      return sentiment;
  }
};

export const mapStatusToString = (
  status: StatusCrawling
): CrawlerJob['status'] => {
  switch (status) {
    case StatusCrawling.Pending:
      return StatusCrawling.Pending;

    case StatusCrawling.Running:
      return StatusCrawling.Running;

    case StatusCrawling.Completed:
      return StatusCrawling.Completed;

    default:
      return StatusCrawling.Pending;
  }
};

export const mapStatusToProgress = (status: StatusCrawling): number => {
  switch (status) {
    case StatusCrawling.Pending:
      return 0;
    case StatusCrawling.Running:
      return 50;
    case StatusCrawling.Completed:
      return 100;
    default:
      return 0;
  }
};

// Function map từ number status (backend) sang string status (frontend)
export const mapNumberStatusToString = (
  numberStatus: number
): StatusCrawling => {
  switch (numberStatus) {
    case StatusCrawlingNumber.Pending:
      return StatusCrawling.Pending;
    case StatusCrawlingNumber.Running:
      return StatusCrawling.Running;
    case StatusCrawlingNumber.Completed:
      return StatusCrawling.Completed;
    default:
      return StatusCrawling.Pending;
  }
};

export const mapStatusNumberToEnum = (
  status: number | StatusCrawlingNumber
): StatusCrawling => {
  const numStatus = typeof status === 'number' ? status : Number(status);

  switch (numStatus) {
    case 0:
    case StatusCrawlingNumber.Pending:
      return StatusCrawling.Pending;
    case 1:
    case StatusCrawlingNumber.Running:
      return StatusCrawling.Running;
    case 2:
    case StatusCrawlingNumber.Completed:
      return StatusCrawling.Completed;
    default:
      return StatusCrawling.Pending;
  }
};

export const mapStatusEnumToNumber = (
  status: StatusCrawling
): StatusCrawlingNumber => {
  switch (status) {
    case StatusCrawling.Pending:
      return StatusCrawlingNumber.Pending;
    case StatusCrawling.Running:
      return StatusCrawlingNumber.Running;
    case StatusCrawling.Completed:
      return StatusCrawlingNumber.Completed;
    default:
      return StatusCrawlingNumber.Pending;
  }
};

export const getStatusEnum = (status: string): StatusCrawling => {
  switch (status) {
    case 'pending':
      return StatusCrawling.Pending;
    case 'running':
      return StatusCrawling.Running;
    case 'completed':
      return StatusCrawling.Completed;
    default:
      return StatusCrawling.Pending;
  }
};

export const getStatusNumberToEnum = (
  status: string | number
): StatusCrawling => {
  const num = typeof status === 'string' ? parseInt(status) : status;
  switch (num) {
    case 0:
      return StatusCrawling.Pending;
    case 1:
      return StatusCrawling.Running;
    case 2:
      return StatusCrawling.Completed;
    default:
      return StatusCrawling.Pending;
  }
};

export const mapStatusFromAPI = (statusNumber: number): StatusCrawling => {
  switch (statusNumber) {
    case 0:
      return StatusCrawling.Pending;
    case 1:
      return StatusCrawling.Running;
    case 2:
      return StatusCrawling.Completed;
    default:
      return StatusCrawling.Pending;
  }
};
