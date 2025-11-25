import { Table, Button, Popconfirm } from "antd";
import { EditOutlined, DeleteOutlined } from '@ant-design/icons';
import type { ColumnsType } from "antd/es/table";
import { UserResponseDto } from "../../types/user";
import dayjs from 'dayjs';  

interface UserTableProps {
  users: UserResponseDto[];
  loading: boolean;
  onEdit: (user: UserResponseDto) => void;
  onDelete: (id: number) => void;
}

const UserTable: React.FC<UserTableProps> = ({
  users,
  loading,
  onEdit,
  onDelete,
}) => {
  const columns: ColumnsType<UserResponseDto> = [
    {
      title: <span style={{ fontWeight: 600, color: '#000' }}>ID</span>,
      dataIndex: "id",
      width: 80,
      render: (text) => <span style={{ fontWeight: 500, color: '#000' }}>{text}</span>
    },
    {
      title: <span style={{ fontWeight: 600, color: '#000' }}>Full Name</span>,
      dataIndex: "fullName",
      render: (text) => <span style={{ color: '#000', fontSize: 14 }}>{text}</span>
    },
    {
      title: <span style={{ fontWeight: 600, color: '#000' }}>Email</span>,
      dataIndex: "email",
      render: (text) => <span style={{ color: '#666', fontSize: 14 }}>{text}</span>
    },
    // Thêm cột CreatedAt
    {
      title: <span style={{ fontWeight: 600, color: '#000' }}>Created At</span>,
      dataIndex: "createdAt",
      render: (text) => <span style={{ color: '#666', fontSize: 14 }}>{dayjs(text).format("DD/MM/YYYY HH:mm")}</span>
    },
    // Thêm cột UpdatedAt
    {
      title: <span style={{ fontWeight: 600, color: '#000' }}>Updated At</span>,
      dataIndex: "updatedAt",
      render: (text) => <span style={{ color: '#666', fontSize: 14 }}>{dayjs(text).format("DD/MM/YYYY HH:mm")}</span>
    },
    {
      title: <span style={{ fontWeight: 600, color: '#000' }}>Actions</span>,
      width: 140,
      align: 'center',
      render: (_, record) => (
        <div style={{ display: "flex", gap: 8, justifyContent: 'center' }}>
          <Button
            type="text"
            icon={<EditOutlined />}
            onClick={() => onEdit(record)}
            style={{
              color: '#000',
              display: 'flex',
              alignItems: 'center',
              justifyContent: 'center'
            }}
          />

          <Popconfirm
            title={<span style={{ fontWeight: 500 }}>Delete User</span>}
            description="Are you sure you want to delete this user?"
            okText="Delete"
            cancelText="Cancel"
            okButtonProps={{ danger: true }}
            onConfirm={() => onDelete(record.id)}
          >
            <Button
              type="text"
              icon={<DeleteOutlined />}
              danger
              style={{
                display: 'flex',
                alignItems: 'center',
                justifyContent: 'center'
              }}
            />
          </Popconfirm>
        </div>
      ),
    },
  ];

  return (
    <div style={{
      background: '#fff',
      border: '1px solid #e8e8e8',
      borderRadius: 8,
      overflow: 'hidden'
    }}>
      <Table
        rowKey="id"
        columns={columns}
        dataSource={users}
        loading={loading}
        pagination={{
          pageSize: 10,
          showTotal: (total) => (
            <span style={{ color: '#000', fontWeight: 500 }}>
              Total {total} users
            </span>
          ),
          showSizeChanger: false,
          style: { marginRight: 16 }
        }}
        style={{ background: '#fff' }}
      />
    </div>
  );
};

export default UserTable;
