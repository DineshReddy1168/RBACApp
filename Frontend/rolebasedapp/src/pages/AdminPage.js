import React, { useState, useEffect } from 'react';
import axios from 'axios';
import { useAuth } from '../context/AuthContext';

const AdminPage = () => {
  const { API_BASE_URL, hasRole, setUser, user: currentUser } = useAuth();
  const [users, setUsers] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  const [roleModalOpen, setRoleModalOpen] = useState(false);
  const [selectedUserId, setSelectedUserId] = useState(null);
  const [selectedNewRole, setSelectedNewRole] = useState('');

  const allRoles = ['Admin', 'Editor', 'Viewer'];

  useEffect(() => {
    if (hasRole('Admin')) {
      fetchUsers();
    } else {
      setLoading(false);
    }
  }, [hasRole]);

  const fetchUsers = async () => {
    try {
      setLoading(true);
      const resp = await axios.get(`${API_BASE_URL}/Users`);
      setUsers(resp.data.items || []);
    } catch (err) {
      setError('Failed to fetch users.');
    } finally {
      setLoading(false);
    }
  };

  const openRoleModal = (userId) => {
    setSelectedUserId(userId);
    setRoleModalOpen(true);
    setSelectedNewRole('');
  };

  const closeRoleModal = () => {
    setRoleModalOpen(false);
    setSelectedUserId(null);
    setSelectedNewRole('');
  };

  const handleAssignRole = async () => {
    if (!selectedNewRole) {
      alert('Please pick a role');
      return;
    }

    try {
      await axios.post(`${API_BASE_URL}/Users/${selectedUserId}/assign-role`, `"${selectedNewRole}"`, {
        headers: { 'Content-Type': 'application/json' },
      });

      await fetchUsers();

      if (selectedUserId === currentUser.id) {
        const updated = await axios.get(`${API_BASE_URL}/Users/${currentUser.id}`);
        const newUserDto = { ...currentUser, roles: updated.data.roles };
        setUser(newUserDto);
        localStorage.setItem('user', JSON.stringify(newUserDto));
      }

      closeRoleModal();
    } catch (err) {
      setError(err.response?.data?.message || 'Failed to assign role.');
    }
  };

  if (!hasRole('Admin')) return <h1>Access Denied</h1>;
  if (loading) return <div>Loading users...</div>;
  if (error) return <p className="error-message">{error}</p>;

  return (
    <div className="admin-container">
      <h2>Admin User Management</h2>

      <div className="user-list">
        {users.map(user => (
          <div key={user.id} className="user-card">
            <h4>{user.username}</h4>
            <p><strong>Roles:</strong> {user.roles.join(', ')}</p>
            <button className="create-btn" onClick={() => openRoleModal(user.id)}>
              Change Role
            </button>
          </div>
        ))}
      </div>

      {roleModalOpen && (
        <div className="content-form-modal">
          <div className="content-form">
            <h3>Assign Role</h3>
            <select value={selectedNewRole} onChange={(e) => setSelectedNewRole(e.target.value)}>
              <option value="">-- Select Role --</option>
              {allRoles.map(r => (
                <option key={r} value={r}>{r}</option>
              ))}
            </select>
            <div className="form-actions">
              <button className="create-btn" onClick={handleAssignRole}>Assign</button>
              <button className="delete-btn" onClick={closeRoleModal}>Cancel</button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
};

export default AdminPage;
