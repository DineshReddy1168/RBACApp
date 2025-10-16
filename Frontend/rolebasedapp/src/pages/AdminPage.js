import React, { useState, useEffect, useCallback } from 'react';
import axios from 'axios';
import { useAuth } from '../context/AuthContext';

const AdminPage = () => {
  const { API_BASE_URL, hasRole, setUser, user: currentUser } = useAuth();

  const [users, setUsers] = useState([]);
  const [error, setError] = useState('');

  const [roleModalOpen, setRoleModalOpen] = useState(false);
  const [selectedUserId, setSelectedUserId] = useState(null);
  const [selectedNewRole, setSelectedNewRole] = useState('');

  const [search, setSearch] = useState('');
  
  const [selectedRole, setSelectedRole] = useState(''); 
  const [page, setPage] = useState(1);
  const [totalPages, setTotalPages] = useState(1);
  
  const allRoles = ['', 'Admin', 'Editor', 'Viewer']; 

  const fetchUsers = useCallback(
    async (searchTerm, roleFilter, pageNumber) => {
      try {
        setError('');

        const params = {  
          search: searchTerm || undefined,
          role: roleFilter || undefined,
          page: pageNumber || 1,
          pageSize: 5,
        };

        const resp = await axios.get(`${API_BASE_URL}/Users`, { params });
        
        setUsers(resp.data.items || []);
        setTotalPages(resp.data.totalPages || 1);
      } catch (err) {
        setError('Failed to fetch users.');
      }
    },
    [API_BASE_URL]
  );

  useEffect(() => {
    if (hasRole('Admin')) {
      fetchUsers(search, selectedRole, page);
    } 
  }, [search, selectedRole, page, hasRole, fetchUsers]);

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
      await axios.post(
        `${API_BASE_URL}/Users/${selectedUserId}/assign-role`,
        `"${selectedNewRole}"`,
        { headers: { 'Content-Type': 'application/json' } }
      );

      await fetchUsers(search, selectedRole, page);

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
  if (error) return <p className="error-message">{error}</p>;

  return (
    <div className="admin-container">
      <h2>Admin User Management</h2>

      {/* Search and Filter */}
      <div style={{ marginBottom: '15px', display: 'flex', gap: '10px', alignItems: 'center' }}>
        <input
          type="text"
          placeholder="Search by username or ID..."
          value={search}
          onChange={(e) => {
            setSearch(e.target.value);
            setPage(1); 
          }}
          style={{ padding: '8px', width: '250px' }}
        />

        <select
          value={selectedRole}
          onChange={(e) => {
            setSelectedRole(e.target.value);
            setPage(1);
          }}
          style={{ padding: '8px' }}
        >
          {allRoles.map((role) => (
            <option key={role} value={role}>
              {role === '' ? 'All Roles' : role}
            </option>
          ))}
        </select>
      </div>

      {/* User list */}
      <div className="user-list">
        {users.length === 0 && <p>No users found.</p>}

        {users.map((user) => (
          <div
            key={user.id}
            className="user-card"
            style={{ marginBottom: '15px', padding: '10px', border: '1px solid #ccc' }}
          >
            <h4>
              {user.username} (ID: {user.id})
            </h4>
            <p>
              <strong>Roles:</strong> {user.roles.join(', ')}
            </p>
            <button className="create-btn" onClick={() => openRoleModal(user.id)}>
              Change Role
            </button>
          </div>
        ))}
      </div>

      {/* Pagination */}
      <div style={{ marginTop: '20px', display: 'flex', alignItems: 'center', gap: '10px' }}>
        <button disabled={page <= 1} onClick={() => setPage(page - 1)}>
          Prev
        </button>
        <span>
          Page {page} of {totalPages}
        </span>
        <button disabled={page >= totalPages} onClick={() => setPage(page + 1)}>
          Next
        </button>
      </div>

      {/* Role Modal */}
      {roleModalOpen && (
        <div
          className="content-form-modal"
          style={{
            position: 'fixed',
            top: 0,
            left: 0,
            right: 0,
            bottom: 0,
            backgroundColor: 'rgba(0,0,0,0.5)',
            display: 'flex',
            justifyContent: 'center',
            alignItems: 'center',
          }}
        >
          <div
            className="content-form"
            style={{ backgroundColor: 'white', padding: '20px', borderRadius: '8px' }}
          >
            <h3>Assign Role</h3>
            <select
              value={selectedNewRole}
              onChange={(e) => setSelectedNewRole(e.target.value)}
              style={{ padding: '8px', width: '100%', marginBottom: '15px' }}
            >
              <option value="">-- Select Role --</option>
              {allRoles
                .filter((r) => r !== '')
                .map((r) => (
                  <option key={r} value={r}>
                    {r}
                  </option>
                ))}
            </select>
            <div
              className="form-actions"
              style={{ display: 'flex', gap: '10px', justifyContent: 'flex-end' }}
            >
              <button className="create-btn" onClick={handleAssignRole}>
                Assign
              </button>
              <button className="delete-btn" onClick={closeRoleModal}>
                Cancel
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
};

export default AdminPage;
