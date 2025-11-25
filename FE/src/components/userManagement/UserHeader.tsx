// ==================== UserHeader.tsx ====================
import { Button } from "antd";
import { PlusOutlined } from '@ant-design/icons';

interface UserHeaderProps {
  onAdd: () => void;
}

const UserHeader: React.FC<UserHeaderProps> = ({ onAdd }) => {
  return (
    <div style={{
      display: 'flex',
      justifyContent: 'space-between',
      alignItems: 'center',
      marginBottom: 32,
      paddingBottom: 20,
      borderBottom: '2px solid #000'
    }}>
      <h1 style={{
        margin: 0,
        fontSize: 32,
        fontWeight: 600,
        color: '#000',
        letterSpacing: '-0.5px'
      }}>
        User Management
      </h1>
      
      <Button 
        type="primary"
        icon={<PlusOutlined />}
        onClick={onAdd}
        size="large"
        style={{
          background: '#000',
          borderColor: '#000',
          fontWeight: 500,
          height: 44,
          padding: '0 28px'
        }}
      >
        Add User
      </Button>
    </div>
  );
};

export default UserHeader;