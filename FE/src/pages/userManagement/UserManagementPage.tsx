import { useState, useEffect } from 'react';
import { Form, message } from 'antd';

import UserHeader from "../../components/userManagement/UserHeader";
import UserTable from "../../components/userManagement/UserTable";
import UserModal from "../../components/userManagement/UserModal";

import userApi from '../../api/userApi';
import { UserResponseDto, UserCreateDto, UserUpdateDto } from '../../types/user';

const UserManagementPage = () => {
  const [users, setUsers] = useState<UserResponseDto[]>([]);
  const [loading, setLoading] = useState(false);
  const [open, setOpen] = useState(false);
  const [editingUser, setEditingUser] = useState<UserResponseDto | null>(null);
  const [form] = Form.useForm();

  // Fetch list users từ API
  const fetchUsers = async () => {
    setLoading(true);
    try {
      const data = await userApi.getAll(); // GET /User
      setUsers(data);
    } catch (err) {
      message.error("Failed to load users");
      console.error(err);
    } finally {
      setLoading(false);
    }
  };

  // Load user khi page mở
  useEffect(() => {
    fetchUsers();
  }, []);

  // Mở modal + xoá form
  const handleAdd = () => {
    form.resetFields();
    setEditingUser(null);
    setOpen(true);
  };

  // Mở modal + set data vào form
  const handleEdit = (user: UserResponseDto) => {
    setEditingUser(user);
    form.setFieldsValue(user);
    setOpen(true);
  };

  // Submit modal (Create hoặc Update)
  const handleOk = async () => {
    try {
      const values = await form.validateFields();
      const { password, ...rest } = values;

      setLoading(true);

      if (editingUser === null) {
        // Create user API
        const dto: UserCreateDto = {
          fullName: rest.fullName,
          email: rest.email,
          password: values.password,
        };

        await userApi.create(dto);
        message.success("User created successfully");

      } else {
        // Update user API
        const dto: UserUpdateDto = {
          id: editingUser.id,
          fullName: rest.fullName,
          email: rest.email,
        };

        await userApi.update(editingUser.id, dto);
        message.success("User updated successfully");
      }

      setOpen(false);
      form.resetFields();
      fetchUsers(); // reload table

    } catch (err) {
      console.error("Validation error:", err);
    } finally {
      setLoading(false);
    }
  };

  // Xóa user
  const handleDelete = async (id: number) => {
    try {
      await userApi.remove(id);
      message.success("User deleted successfully");
      fetchUsers();
    } catch (err) {
      message.error("Failed to delete user");
      console.error(err);
    }
  };

  // Đóng modal
  const handleCancel = () => {
    setOpen(false);
    form.resetFields();
  };

  return (
    <div
      style={{
        minHeight: '100vh',
        background: '#fff',
        padding: '40px 48px',
      }}
    >
      <div
        style={{
          maxWidth: 1400,
          margin: '0 auto',
        }}
      >
        {/* Header */}
        <UserHeader onAdd={handleAdd} />

        {/* Table */}
        <UserTable
          users={users}
          loading={loading}
          onEdit={handleEdit}
          onDelete={handleDelete}
        />

        {/* Modal Create/Edit */}
        <UserModal
          open={open}
          onOk={handleOk}
          onCancel={handleCancel}
          editingUser={editingUser}
          form={form}
        />
      </div>
    </div>
  );
};

export default UserManagementPage;
