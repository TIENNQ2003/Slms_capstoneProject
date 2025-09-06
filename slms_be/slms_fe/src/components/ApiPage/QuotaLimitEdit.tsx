import React, { useEffect, useState } from 'react';
import {
    Modal,
    Form,
    InputNumber,
    message,
    DatePicker,
    Input,
} from 'antd';
import axiosInstance from '../../configs/AxiosConfig';
import dayjs from 'dayjs';

interface ApiKeyItem {
    id: string;
    apiKey: string;
    quotaLimit: number;
    quotaUsed: number;
    lastCheckedAt: string;
    expiresAt: string;
}

interface ApiKeyEditProps {
    open: boolean;
    onClose: () => void;
    onSuccess: () => void;
    initialData: ApiKeyItem;
}

export const QuotaLimitEdit: React.FC<ApiKeyEditProps> = ({
    open,
    onClose,
    onSuccess,
    initialData,
}) => {
    const [form] = Form.useForm();
    const [loading, setLoading] = useState(false);
    const [hasErrors, setHasErrors] = useState(false);

    useEffect(() => {
        if (open && initialData) {
            form.setFieldsValue({
                apiKey: initialData.apiKey,
                quotaLimit: initialData.quotaLimit,
                quotaUsed: initialData.quotaUsed,
                lastCheckedAt: initialData.lastCheckedAt ? dayjs(initialData.lastCheckedAt) : null,
                expiresAt: initialData.expiresAt ? dayjs(initialData.expiresAt) : null,
            });
            // Reset error state khi mở modal
            setHasErrors(false);
            checkFormErrors();
        }
    }, [open, initialData, form]);

    // Hàm kiểm tra lỗi form
    const checkFormErrors = () => {
        const fieldsError = form.getFieldsError();
        const hasFieldErrors = fieldsError.some(({ errors }) => errors.length > 0);

        // Kiểm tra required fields
        const values = form.getFieldsValue();
        const hasEmptyRequired = !values.apiKey || !values.quotaLimit ||
            values.quotaUsed === null || values.quotaUsed === undefined ||
            !values.lastCheckedAt || !values.expiresAt;

        setHasErrors(hasFieldErrors || hasEmptyRequired);
    };

    // Frontend validation
    const validateQuotaUsed = (_: any, value: number) => {
        const quotaLimit = form.getFieldValue('quotaLimit');
        if (value && quotaLimit && value > quotaLimit) {
            return Promise.reject(new Error('Quota đã sử dụng không được vượt quá quota giới hạn'));
        }
        return Promise.resolve();
    };

    const validateExpiresAt = (_: any, value: dayjs.Dayjs) => {
        if (value && value.isBefore(dayjs(), 'day')) {
            return Promise.reject(new Error('Ngày hết hạn phải lớn hơn ngày hiện tại'));
        }
        const lastCheckedAt = form.getFieldValue('lastCheckedAt');
        if (value && lastCheckedAt && value.isBefore(lastCheckedAt, 'day')) {
            return Promise.reject(new Error('Ngày hết hạn phải lớn hơn ngày thanh toán cuối'));
        }
        return Promise.resolve();
    };

    const validateLastCheckedAt = (_: any, value: dayjs.Dayjs) => {
        const expiresAt = form.getFieldValue('expiresAt');
        if (value && expiresAt && value.isAfter(expiresAt, 'day')) {
            return Promise.reject(new Error('Ngày thanh toán cuối phải nhỏ hơn ngày hết hạn'));
        }
        return Promise.resolve();
    };

    // Hàm xử lý khi field thay đổi
    const handleFieldChange = () => {
        // Delay một chút để đợi validation hoàn tất
        setTimeout(() => {
            checkFormErrors();
        }, 100);
    };

    const handleSubmit = async () => {
        try {
            const values = await form.validateFields();

            const body = {
                id: initialData.id,
                apiKey: values.apiKey,
                quotaLimit: values.quotaLimit,
                quotaUsed: values.quotaUsed,
                lastCheckedAt: values.lastCheckedAt
                    ? values.lastCheckedAt.add(7, 'hour').toISOString()
                    : null,
                expiresAt: values.expiresAt
                    ? values.expiresAt.add(7, 'hour').toISOString()
                    : null,
            };

            setLoading(true);
            const response = await axiosInstance.put(`/api-key/quota-limit/${initialData.id}`, body);

            // Kiểm tra response từ backend
            if (response.data.statusCode === "200") {
                message.success(response.data.message || 'Cập nhật API thành công!');
                onSuccess();
                onClose();
            } else {
                // Hiển thị lỗi từ backend
                message.error(response.data.message || 'Có lỗi đã xảy ra khi cập nhật API');
            }
        } catch (err: any) {
            console.error(err);

            // Xử lý lỗi từ response
            if (err.response?.data?.message) {
                message.error(err.response.data.message);
            } else if (err.response?.data?.errors) {
                // Xử lý validation errors từ backend
                const errors = err.response.data.errors;
                Object.keys(errors).forEach(field => {
                    message.error(`${field}: ${errors[field].join(', ')}`);
                });
            } else {
                message.error('Có lỗi đã xảy ra khi cập nhật API');
            }
        } finally {
            setLoading(false);
        }
    };

    return (
        <Modal
            title="Cập nhật API"
            open={open}
            onCancel={onClose}
            onOk={handleSubmit}
            confirmLoading={loading}
            okText="Cập nhật"
            cancelText="Hủy"
            okButtonProps={{ disabled: hasErrors || loading }} // Disable nút khi có lỗi
        >
            <Form
                form={form}
                layout="vertical"
                onFieldsChange={handleFieldChange} // Lắng nghe sự thay đổi của form
            >
                <Form.Item
                    label="Mã API"
                    name="apiKey"
                    rules={[
                        { required: true, message: 'Vui lòng nhập mã API' },
                    ]}
                >
                    <Input.Password
                        placeholder="Nhập mã API"
                        onChange={handleFieldChange}
                    />
                </Form.Item>

                <Form.Item
                    label="Số lượt giới hạn"
                    name="quotaLimit"
                    rules={[
                        { required: true, message: 'Vui lòng nhập giới hạn' },
                        { type: 'number', min: 1, message: 'Giới hạn cho API phải lớn hơn 0' }
                    ]}
                >
                    <InputNumber
                        min={1}
                        style={{ width: '100%' }}
                        onChange={() => {
                            form.validateFields(['quotaUsed']);
                            handleFieldChange();
                        }}
                    />
                </Form.Item>

                <Form.Item
                    label="Đã sử dụng"
                    name="quotaUsed"
                    rules={[
                        { required: true, message: 'Vui lòng nhập giá trị đã sử dụng' },
                        { type: 'number', min: 0, message: 'Giá trị đã sử dụng cho API phải lớn hơn hoặc 0' },
                        { validator: validateQuotaUsed }
                    ]}
                >
                    <InputNumber
                        min={0}
                        style={{ width: '100%' }}
                        onChange={handleFieldChange}
                    />
                </Form.Item>

                <Form.Item
                    label="Ngày thanh toán cuối"
                    name="lastCheckedAt"
                    rules={[
                        { required: true, message: 'Vui lòng chọn ngày thanh toán' },
                        { validator: validateLastCheckedAt }
                    ]}
                >
                    <DatePicker
                        style={{ width: '100%' }}
                        onChange={() => {
                            form.validateFields(['expiresAt']);
                            handleFieldChange();
                        }}
                    />
                </Form.Item>

                <Form.Item
                    label="Ngày hết hạn"
                    name="expiresAt"
                    rules={[
                        { required: true, message: 'Vui lòng chọn ngày hết hạn' },
                        { validator: validateExpiresAt }
                    ]}
                >
                    <DatePicker
                        style={{ width: '100%' }}
                        onChange={() => {
                            form.validateFields(['lastCheckedAt']);
                            handleFieldChange();
                        }}
                    />
                </Form.Item>
            </Form>
        </Modal>
    );
};