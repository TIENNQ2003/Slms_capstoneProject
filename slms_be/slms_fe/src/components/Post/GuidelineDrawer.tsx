import React from 'react';
import { Drawer, Typography } from 'antd';
import ReactMarkdown from 'react-markdown';
import { BarChartOutlined } from '@ant-design/icons';

interface GuidelineDrawerProps {
    open: boolean;
    onClose: () => void;
}

const markdownContent = `
# 📊 Media Effect & Crisis Detection Guidelines

## 1. Media Effect Scoring (0–4)

**Formula:**  
\`Engagement Rate = (Reactions + Comments + Shares) / Views\`

**Platform Thresholds:**

| Platform | Viral Rate | Very Positive |
|----------|------------|----------------|
| Facebook | >0.1%      | >=0.1%         |
| YouTube  | >5%        | >=5%           |
| TikTok   | >10%       | >=10%          |

**Score Meaning:**
- 0: Rất kém
- 1: Kém
- 2: Trung lập
- 3: Tốt
- 4: Rất tốt / lan truyền

---

## 2. Crisis Detection

### 🧠 Dựa trên:
- **Tỷ lệ bình luận tiêu cực**
- **Tỷ lệ angry (Facebook)**
- **Tốc độ lan truyền (Share / View)**

### ⚠️ Cảnh báo nếu:
- Negative ≥ 40%
- Angry ≥ 7.5%
- Share ≥ 1.5%

### 🚨 Khủng hoảng nếu:
- Negative ≥ 60%
- Angry ≥ 15% **hoặc** Share ≥ 3%

`;

const GuidelineDrawer: React.FC<GuidelineDrawerProps> = ({ open, onClose }) => {
    return (
        <Drawer
            title={
                <div style={{ display: 'flex', alignItems: 'center', gap: 8 }}>
                    <BarChartOutlined style={{ fontSize: 20, color: '#1890ff' }} />
                    <span>Hướng dẫn tính Media Effect & Crisis</span>
                </div>
            }
            placement="right"
            width={540}
            onClose={onClose}
            open={open}
            bodyStyle={{ padding: '24px 16px' }}
        >
            <Typography.Paragraph>
                <ReactMarkdown>{markdownContent}</ReactMarkdown>
            </Typography.Paragraph>
        </Drawer>
    );
};

export default GuidelineDrawer;
