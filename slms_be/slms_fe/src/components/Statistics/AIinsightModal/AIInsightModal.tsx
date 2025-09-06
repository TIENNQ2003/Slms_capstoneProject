import React, { useState } from 'react';
import { Button, Modal, Spin, Typography } from 'antd';
import AutoAwesomeIcon from '@mui/icons-material/AutoAwesome';
import { AIInsightModalProps } from '../../../types/statistic/interface/statistic.interface';
import axios from 'axios';
import './AIInsightModal.css';

interface AIResponseProps {
  content: string;
}

export function AIInsightModal<T>({
  dataForAI,
  ChartComponent,
}: AIInsightModalProps<T>) {
  const [visible, setVisible] = useState(false);
  const [loading, setLoading] = useState(false);
  const [aiResult, setAIResult] = useState<string>('');

  const handleAnalyze = async () => {
    setVisible(true);
    setLoading(true);

    try {
      const apiKey = 'AIzaSyAjxD272l1vE9ZwqaII-0t1U5dOpcOli_4';
      const geminiUrl = `https://generativelanguage.googleapis.com/v1beta/models/gemini-1.5-flash:generateContent?key=${apiKey}`;

      const payload = {
        contents: [
          {
            parts: [
              {
                text: `
  Bạn là một chuyên gia phân tích dữ liệu social media.
  
  
  Yêu cầu:
  1. Phân tích sự thay đổi theo thời gian (tăng/giảm từng loại tương tác theo ngày).
  2. Nhận xét tổng quan về mức độ tương tác: ngày nào cao nhất, thấp nhất, sự đột biến nếu có.
  3. Gợi ý nguyên nhân hoặc insight khả thi từ dữ liệu.
  4.Hãy đưa ra các tác động tích cực tiêu cực
  
  Dữ liệu JSON:
  
  ${JSON.stringify(dataForAI, null, 2)}
                `,
              },
            ],
          },
        ],
      };

      const response = await axios.post(geminiUrl, payload, {
        headers: {
          'Content-Type': 'application/json',
        },
      });

      const aiText =
        response.data.candidates?.[0]?.content?.parts?.[0]?.text ??
        'Không nhận được kết quả từ AI.';

      setAIResult(aiText);
    } catch (error) {
      console.error('AI Analysis Error:', error);
      setAIResult('Phân tích AI thất bại. Hãy thử lại sau.');
    } finally {
      setLoading(false);
    }
  };

  const formatAIResult = (text: string) => {
    return text
      .replace(/^## (.*)$/gm, '<h2>$1</h2>')
      .replace(/\*\*(.*?)\*\*/g, '<strong>$1</strong>')
      .replace(/^\* (.*)$/gm, '<li>$1</li>')
      .replace(/\n{2,}/g, '<br/>');
  };
  return (
    <>
      <Button
        icon={
          <AutoAwesomeIcon
            style={{
              color: '#1976d2',
              cursor: 'pointer',
              fontSize: 20,
            }}
          />
        }
        type="text"
        onClick={handleAnalyze}
        style={{
          display: 'inline-flex',
          alignItems: 'center',
          justifyContent: 'center',
          boxShadow: '0 2px 6px rgba(0,0,0,0.15)',
        }}
      ></Button>

      <Modal
        title="AI Insight - Phân Tích Biểu Đồ"
        open={visible}
        onCancel={() => setVisible(false)}
        footer={null}
        width={1000}
      >
        {loading ? (
          <Spin tip="AI đang phân tích..." />
        ) : (
          <div style={{ display: 'flex', gap: 16 }}>
            <div style={{ flex: 1 }}>{ChartComponent}</div>

            <div style={{ flex: 1, maxHeight: 400, overflowY: 'auto' }}>
              <Typography.Paragraph strong>
                Kết quả phân tích AI:
              </Typography.Paragraph>
              <div
                className="ai-result-content"
                dangerouslySetInnerHTML={{ __html: formatAIResult(aiResult) }}
              />

              <Typography.Paragraph
                className="ai-warning-text"
                style={{ marginTop: 16 }}
              >
                ⚠️ Phân tích của AI có thể gây nhầm lẫn và không hoàn toàn chính
                xác. Hãy kiểm tra thông tin thật kỹ!
              </Typography.Paragraph>
            </div>
          </div>
        )}
      </Modal>
    </>
  );
}
