import { useNavigate } from 'react-router-dom';
import { Button, Typography } from 'antd';
import { LeftOutlined } from '@ant-design/icons';

const { Title } = Typography;

interface BackBtnIconProps {
    to: string;
}

const BackBtnIcon: React.FC<BackBtnIconProps> = ({ to }) => {
    const navigate = useNavigate();

    return (
        <Button
            type="default"
            shape="circle"
            icon={<LeftOutlined />}
            onClick={() => navigate(to)}
            style={{
                marginRight: 16,
            }}
        />
    );
};

export default BackBtnIcon;
