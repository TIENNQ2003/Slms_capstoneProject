import React, { useState } from 'react';
import { Button, Input, Modal, Spin, Typography } from 'antd';
import AutoAwesomeIcon from '@mui/icons-material/AutoAwesome';
import axios from 'axios';
import './AIInsightModal.css';

interface WithAIInsightProps<T> {
  dataForAI: T[];
  children: React.ReactNode;
  prompt?: string;
}

export function WithAIInsight<T>({
  dataForAI,
  children,
  prompt,
}: WithAIInsightProps<T>) {
  const [visible, setVisible] = useState(false);
  const [loading, setLoading] = useState(false);
  const [aiResult, setAIResult] = useState<string>('');
  const [followUp, setFollowUp] = useState<string[]>([]);
  const [userQuestion, setUserQuestion] = useState<string>('');
  const [followUpLoading, setFollowUpLoading] = useState(false);

  const apiKey = 'AIzaSyAjxD272l1vE9ZwqaII-0t1U5dOpcOli_4';
  const geminiUrl = `https://generativelanguage.googleapis.com/v1beta/models/gemini-1.5-flash:generateContent?key=${apiKey}`;

  const handleAnalyze = async () => {
    setVisible(true);
    setLoading(true);
    setAIResult('');
    setFollowUp([]);
    try {
      const payload = {
        contents: [
          {
            parts: [
              {
                text: `
${prompt || 'Hãy phân tích dữ liệu sau và đưa ra insight.'}

Dữ liệu JSON:

${JSON.stringify(dataForAI, null, 2)}
              `,
              },
            ],
          },
        ],
      };

      const response = await axios.post(geminiUrl, payload, {
        headers: { 'Content-Type': 'application/json' },
      });

      const aiText =
        response.data.candidates?.[0]?.content?.parts?.[0]?.text ??
        'Không có kết quả từ AI.';
      setAIResult(aiText);
    } catch (error) {
      console.error('Lỗi AI:', error);
      setAIResult('Phân tích AI thất bại.');
    } finally {
      setLoading(false);
    }
  };

  const handleFollowUp = async () => {
    if (!userQuestion.trim()) return;

    setFollowUpLoading(true);

    try {
      const payload = {
        contents: [
          {
            parts: [
              {
                text: `
Bạn là chuyên gia Social Media. Dữ liệu gốc:

${JSON.stringify(dataForAI, null, 2)}

Kết quả AI trước đó:

${aiResult}

Câu hỏi follow-up của người dùng:

"${userQuestion}"
                `,
              },
            ],
          },
        ],
      };

      const response = await axios.post(geminiUrl, payload, {
        headers: { 'Content-Type': 'application/json' },
      });

      const reply =
        response.data.candidates?.[0]?.content?.parts?.[0]?.text ??
        'AI không trả lời được câu hỏi này.';

      setFollowUp((prev) => [
        ...prev,
        `**Q:** ${userQuestion}\n\n**A:** ${reply}`,
      ]);
      setUserQuestion('');
    } catch (error) {
      console.error('Lỗi Follow-up AI:', error);
    } finally {
      setFollowUpLoading(false);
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
      <div style={{ position: 'relative' }}>
        {children}

        <Button
          icon={<AutoAwesomeIcon style={{ color: '#1976d2' }} />}
          type="text"
          onClick={handleAnalyze}
          style={{
            position: 'absolute',
            top: 8,
            right: 8,
            boxShadow: '0 2px 6px rgba(0,0,0,0.15)',
          }}
        />
      </div>

      <Modal
        title="AI Insight - Phân Tích Biểu Đồ"
        open={visible}
        onCancel={() => setVisible(false)}
        footer={null}
        width={1200}
      >
        {loading ? (
          <Spin tip="AI đang phân tích..." />
        ) : (
          <div style={{ display: 'flex', gap: 16 }}>
            <div style={{ flex: 1 }}>{children}</div>

            <div style={{ flex: 1, maxHeight: 500, overflowY: 'auto' }}>
              <Typography.Paragraph strong>
                Kết quả phân tích AI:
              </Typography.Paragraph>
              <div
                className="ai-result-content"
                dangerouslySetInnerHTML={{ __html: formatAIResult(aiResult) }}
              />

              {/* Các câu hỏi follow-up */}
              {followUp.map((text, idx) => (
                <div
                  key={idx}
                  style={{
                    marginTop: 12,
                    padding: 8,
                    background: '#f5f5f5',
                    borderRadius: 4,
                  }}
                  dangerouslySetInnerHTML={{ __html: formatAIResult(text) }}
                />
              ))}

              {/* Input cho user hỏi thêm */}
              <div style={{ marginTop: 16 }}>
                <Input.TextArea
                  placeholder="Nhập câu hỏi follow-up..."
                  value={userQuestion}
                  onChange={(e) => setUserQuestion(e.target.value)}
                  autoSize={{ minRows: 2, maxRows: 4 }}
                />
                <Button
                  type="primary"
                  onClick={handleFollowUp}
                  loading={followUpLoading}
                  style={{ marginTop: 8 }}
                  disabled={!userQuestion.trim()}
                >
                  Gửi câu hỏi
                </Button>
              </div>

              <Typography.Paragraph
                className="ai-warning-text"
                style={{ marginTop: 16 }}
              >
                ⚠️ Phân tích AI có thể không hoàn toàn chính xác.
              </Typography.Paragraph>
            </div>
          </div>
        )}
      </Modal>
    </>
  );
}
