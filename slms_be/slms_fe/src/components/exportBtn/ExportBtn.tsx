import React, { useState } from 'react';
import { Button, Modal, Tooltip, message } from 'antd';
import { SettingOutlined, FilePptOutlined } from '@ant-design/icons';
import axiosInstance from '../../configs/AxiosConfig';
import html2canvas from 'html2canvas';
import dayjs from 'dayjs';
import { useFilterContext } from '../Statistics/MaterialComponent/StatisticFilterContext';

interface ExportBtnProps {
    chartRefs: { ref: React.RefObject<HTMLDivElement>; placeholderAltText: string }[];
    userName: string;
    postCount: number;
    commentCount: number;
    reactionCount: number;
}

const colorHexToEnum: Record<string, number> = {
    '#FFFDF9': 0,
    '#00c853': 1,
    '#2196f3': 2,
    '#ff3d00': 3,
    '#000000': 4,
    '#ffeb3b': 5,
    '#ff9800': 6,
    '#9c27b0': 7,
};

const ExportBtn: React.FC<ExportBtnProps> = ({
    chartRefs,
    userName,
    postCount,
    commentCount,
    reactionCount
}) => {
    const { filter } = useFilterContext();
    const [accentColor, setAccentColor] = useState<string>('#FFFDF9');
    const [customHex, setCustomHex] = useState<string>('');
    const [logoPreview, setLogoPreview] = useState<string | null>(null);
    const [loading, setLoading] = useState(false);
    const [openSettings, setOpenSettings] = useState(false);

    // File validation constants
    const MAX_FILE_SIZE = 2 * 1024 * 1024; // 2MB in bytes
    const ALLOWED_FILE_TYPES = ['image/jpeg', 'image/jpg', 'image/png'];

    // Validation functions
    const validateFile = (file: File): { isValid: boolean; errorMessage?: string } => {
        // Check file type
        if (!ALLOWED_FILE_TYPES.includes(file.type)) {
            return {
                isValid: false,
                errorMessage: 'Định dạng file không được hỗ trợ'
            };
        }

        // Check file size
        if (file.size > MAX_FILE_SIZE) {
            const fileSizeInMB = Math.round((file.size / (1024 * 1024)) * 100) / 100;
            return {
                isValid: false,
                errorMessage: `Kích thước file (${fileSizeInMB}MB) vượt quá giới hạn cho phép (2MB).`
            };
        }

        return { isValid: true };
    };

    const validateHexColor = (hex: string): { isValid: boolean; errorMessage?: string } => {
        if (!hex || hex.trim() === '') {
            return { isValid: true }; // Empty is valid, will use default
        }

        const cleanHex = hex.trim().replace('#', '');

        // Check if it's exactly 6 characters
        if (cleanHex.length !== 6) {
            return {
                isValid: false,
                errorMessage: 'Mã màu HEX phải có đúng 6 ký tự (ví dụ: #FF0000 hoặc FF0000).'
            };
        }

        // Check if all characters are valid hex characters
        if (!/^[0-9A-Fa-f]{6}$/.test(cleanHex)) {
            return {
                isValid: false,
                errorMessage: 'Mã màu HEX không hợp lệ. Chỉ được sử dụng ký tự 0-9 và A-F.'
            };
        }

        return { isValid: true };
    };

    const handleFileUpload = (e: React.ChangeEvent<HTMLInputElement>) => {
        const file = e.target.files?.[0];
        if (!file) return;

        // Client-side validation
        const validation = validateFile(file);
        if (!validation.isValid) {
            message.error(validation.errorMessage);
            return;
        }

        // Process file
        const reader = new FileReader();
        reader.onload = () => {
            const base64 = reader.result as string;
            setLogoPreview(base64);
        };
        reader.readAsDataURL(file);
    };

    const getChartImages = async () => {
        const results: { placeholderAltText: string; base64: string }[] = [];
        for (const chart of chartRefs) {
            if (chart.ref.current) {
                const canvas = await html2canvas(chart.ref.current);
                const base64 = canvas.toDataURL('image/png');
                results.push({
                    placeholderAltText: chart.placeholderAltText,
                    base64,
                });
            }
        }
        return results;
    };

    const handleHexColorChange = (value: string) => {
        setCustomHex(value);
        setAccentColor(value);

        // Validate hex color on change
        if (value.trim() !== '') {
            const validation = validateHexColor(value);
            if (!validation.isValid && validation.errorMessage) {
                message.error(validation.errorMessage);
            }
        }
    };

    const handleExport = async () => {
        // Validate hex color before export
        if (customHex && customHex.trim() !== '') {
            const hexValidation = validateHexColor(customHex);
            if (!hexValidation.isValid) {
                message.error(hexValidation.errorMessage);
                return;
            }
        }

        setLoading(true);
        try {
            const chartImages = await getChartImages();

            const payload = {
                topicName: filter.topicName ?? '',
                isTopic: !!filter.topicId,
                userName,
                fromDate: filter.fromDate,
                toDate: filter.toDate,
                nowDate: dayjs().format('YYYY-MM-DD'),
                postCount,
                commentCount,
                reactionCount,
                mainColorEnum: colorHexToEnum[accentColor] ?? null,
                mainColorHex: customHex || null,
                logoBase64: logoPreview,
                charts: chartImages,
            };

            const response = await axiosInstance.post('/exportToPowerpoints/export-powerpoint', payload, {
                responseType: 'blob',
            });

            const blob = new Blob([response.data], {
                type: 'application/vnd.openxmlformats-officedocument.presentationml.presentation',
            });

            const link = document.createElement('a');
            link.href = window.URL.createObjectURL(blob);
            link.download = 'slms_general_report.pptx';
            document.body.appendChild(link);
            link.click();
            link.remove();

            message.success('Xuất tệp PowerPoint thành công');
        } catch (error: any) {
            message.error('Có lỗi xảy ra khi xuất tệp tin');

            // Handle validation errors from backend
            if (error.response?.status === 400 && error.response?.data?.message) {
                message.error(error.response.data.message);
            } else if (error.response?.status === 500) {
                message.error('Có lỗi xảy ra khi xuất tệp tin');
            } else if (error.response?.data?.message) {
                message.error(error.response.data.message);
            } else {
                message.error('Có lỗi xảy ra khi xuất tệp tin');
            }
        } finally {
            setLoading(false);
        }
    };

    return (
        <div style={{ display: 'flex', alignItems: 'center' }}>
            <Button
                style={{ borderBottomRightRadius: 0, borderTopRightRadius: 0, width: 145 }}
                type="primary"
                icon={<FilePptOutlined />}
                onClick={handleExport}
                loading={loading}
            >
                Tải xuống PPTX
            </Button>

            <Tooltip title="Tuỳ chọn xuất file">
                <Button
                    style={{ borderRadius: 10, borderBottomLeftRadius: 0, borderTopLeftRadius: 0 }}
                    icon={<SettingOutlined />}
                    onClick={() => setOpenSettings(true)}
                />
            </Tooltip>

            <Modal
                title="Tùy chọn xuất tệp PowerPoint (.pptx)"
                open={openSettings}
                onCancel={() => setOpenSettings(false)}
                footer={null}
            >
                <hr style={{ width: '95%', marginLeft: 0, marginTop: 10 }} />
                <div style={{ display: 'flex', flexDirection: 'column', gap: 24 }}>
                    {/* Upload logo */}
                    <div>
                        <p style={{ fontWeight: 600, marginBottom: 10 }}>Thêm logo</p>
                        <div
                            style={{
                                border: '2px dashed #d9d9d9',
                                borderRadius: 8,
                                padding: 24,
                                textAlign: 'center',
                                cursor: 'pointer',
                                background: '#fafafa',
                            }}
                            onClick={() => document.getElementById('logoUpload')?.click()}
                        >
                            <p style={{ color: '#999', marginBottom: 4 }}>Thêm ảnh hoặc logo</p>
                            {logoPreview && (
                                <img
                                    src={logoPreview}
                                    alt="Xem trước logo"
                                    style={{
                                        maxWidth: '100%',
                                        maxHeight: 150,
                                        marginTop: 16,
                                        borderRadius: 8,
                                    }}
                                />
                            )}
                            <p style={{ fontSize: 12, color: '#aaa' }}>
                                Hỗ trợ: JPG, PNG &nbsp;&nbsp;&nbsp;|&nbsp;&nbsp;&nbsp; Tối đa: 2MB
                            </p>
                            <input
                                type="file"
                                accept=".jpg,.jpeg,.png"
                                style={{ display: 'none' }}
                                id="logoUpload"
                                onChange={handleFileUpload}
                            />
                        </div>
                        {logoPreview && (
                            <div style={{ marginTop: 8, textAlign: 'center' }}>
                                <Button
                                    type="link"
                                    size="small"
                                    onClick={() => setLogoPreview(null)}
                                    style={{ color: '#ff4d4f' }}
                                >
                                    Xóa logo
                                </Button>
                            </div>
                        )}
                    </div>

                    {/* Accent color picker */}
                    <div>
                        <p style={{ fontWeight: 600, marginBottom: 10 }}>Chọn màu nền chủ đạo</p>
                        <div style={{ display: 'flex', gap: 30, flexWrap: 'wrap', justifyContent: 'center' }}>
                            {Object.keys(colorHexToEnum).map((color) => (
                                <div
                                    key={color}
                                    onClick={() => {
                                        setAccentColor(color);
                                        setCustomHex('');
                                    }}
                                    style={{
                                        width: 28,
                                        height: 28,
                                        borderRadius: '50%',
                                        background: color,
                                        border: accentColor === color ? '3px solid #999' : '2px solid white',
                                        boxShadow: '0 0 0 1px #d9d9d9',
                                        cursor: 'pointer',
                                    }}
                                />
                            ))}
                        </div>

                        <div style={{ marginTop: 16, display: 'flex', alignItems: 'center', gap: 12 }}>
                            <span style={{ fontSize: 14 }}>Tự chọn màu:</span>
                            <input
                                type="text"
                                placeholder="mã #HEX"
                                value={customHex}
                                onChange={(e) => handleHexColorChange(e.target.value)}
                                style={{
                                    border: '1px solid #ccc',
                                    borderRadius: 4,
                                    padding: '4px 8px',
                                    width: 100,
                                }}
                            />
                            <div
                                style={{
                                    width: 28,
                                    height: 28,
                                    borderRadius: 4,
                                    background: accentColor || '#eee',
                                    border: '1px solid #ccc',
                                }}
                            />
                        </div>
                    </div>

                    {/* Buttons */}
                    <div style={{ display: 'flex', justifyContent: 'flex-end', gap: 8 }}>
                        <Button onClick={() => setOpenSettings(false)}>Đóng</Button>
                        <Button type="primary" onClick={() => setOpenSettings(false)}>
                            Lưu
                        </Button>
                    </div>
                </div>
            </Modal>
        </div>
    );
};

export default ExportBtn;