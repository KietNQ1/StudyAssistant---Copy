import { Modal, Form, Input, FormInstance } from "antd";
import { UserResponseDto } from "../../types/user";

interface UserModalProps {
  open: boolean;
  onOk: () => void;
  onCancel: () => void;
  editingUser: UserResponseDto | null;
  form: FormInstance<any>;
}

const UserModal: React.FC<UserModalProps> = ({
  open,
  onOk,
  onCancel,
  editingUser,
  form,
}) => {
  return (
    <Modal
      title={
        <span style={{ fontSize: 20, fontWeight: 600, color: '#000' }}>
          {editingUser ? 'Edit User' : 'Create New User'}
        </span>
      }
      open={open}
      onOk={onOk}
      onCancel={onCancel}
      okText={editingUser ? 'Save Changes' : 'Create'}
      cancelText="Cancel"
      width={500}
      okButtonProps={{
        style: { 
          background: '#000', 
          borderColor: '#000', 
          height: 40,
          fontWeight: 500
        }
      }}
      cancelButtonProps={{
        style: { height: 40 }
      }}
    >
      <Form form={form} layout="vertical" style={{ marginTop: 24 }}>
        <Form.Item
          label={
            <span style={{ fontWeight: 500, color: '#000', fontSize: 14 }}>
              Full Name
            </span>
          }
          name="fullName"
          rules={[{ required: true, message: 'Please enter full name' }]}
        >
          <Input 
            placeholder="Enter full name" 
            style={{ height: 42 }}
          />
        </Form.Item>

        <Form.Item
          label={
            <span style={{ fontWeight: 500, color: '#000', fontSize: 14 }}>
              Email Address
            </span>
          }
          name="email"
          rules={[
            { required: true, message: 'Please enter email' },
            { type: 'email', message: 'Invalid email format' }
          ]}
        >
          <Input 
            placeholder="user@example.com" 
            style={{ height: 42 }}
          />
        </Form.Item>

        {!editingUser && (
          <Form.Item
            label={
              <span style={{ fontWeight: 500, color: '#000', fontSize: 14 }}>
                Password
              </span>
            }
            name="password"
            rules={[
              { required: true, message: 'Please enter password' },
              { min: 6, message: 'Password must be at least 6 characters' }
            ]}
          >
            <Input.Password 
              placeholder="Enter password" 
              style={{ height: 42 }}
            />
          </Form.Item>
        )}
      </Form>
    </Modal>
  );
};

export default UserModal;