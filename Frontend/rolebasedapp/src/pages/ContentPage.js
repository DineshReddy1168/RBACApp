import React, { useState, useEffect } from 'react';
import axios from 'axios';
import { useAuth } from '../context/AuthContext';

const ContentPage = () => {
  const { API_BASE_URL, user } = useAuth();
  const [contentList, setContentList] = useState([]);
  const [showCreateForm, setShowCreateForm] = useState(false);
  const [editingId, setEditingId] = useState(null);
  const [title, setTitle] = useState('');
  const [body, setBody] = useState('');
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');
  const [toastType, setToastType] = useState('success'); // 'success' or 'delete'
  const [showDeleteModal, setShowDeleteModal] = useState(false);
  const [deleteItemId, setDeleteItemId] = useState(null);

  // Unified search and pagination
  const [search, setSearch] = useState('');
  const [page, setPage] = useState(1);
  const [totalPages, setTotalPages] = useState(1);
  const pageSize = 3;

  const isAdmin = user?.roles?.includes('Admin');
  const isEditor = user?.roles?.includes('Editor');
  const isViewer = user?.roles?.includes('Viewer');

  const canCreate = isAdmin || isEditor;
  const canEdit = isAdmin || isEditor;
  const canDelete = isAdmin;

  useEffect(() => {
    fetchContent();
  }, [search, page]);

  useEffect(() => {
    if (success || error) {
      const timer = setTimeout(() => {
        setSuccess('');
        setError('');
      }, 2000);
      return () => clearTimeout(timer);
    }
  }, [success, error]);

  const fetchContent = async () => {
    try {
      setError('');
      const res = await axios.get(`${API_BASE_URL}/Content/filter`, {
        params: {
          search,
          page,
          pageSize,
        },
      });

      const { items, totalPages } = res.data;
      setContentList(items);
      setTotalPages(totalPages);
    } catch (err) {
      setError('Failed to load content.');
      console.error(err);
    }
  };

  const handleCreate = async (e) => {
    e.preventDefault();
    setError('');
    setSuccess('');

    if (!title || !body) {
      setError('Please fill in all fields.');
      return;
    }

    try {
      await axios.post(`${API_BASE_URL}/Content`, {
        title,
        body,
        createdBy: user.username,
      });

      setToastType('success');
      setSuccess('Content created successfully!');
      setTitle('');
      setBody('');
      setShowCreateForm(false);
      setPage(1);
      fetchContent();
    } catch (err) {
      setError(err.response?.data?.message || 'Failed to create content.');
    }
  };

  const handleEdit = (item) => {
    setEditingId(item.id);
    setTitle(item.title);
    setBody(item.body);
    setError('');
    setSuccess('');
    setShowCreateForm(false);
  };

  const handleUpdate = async (e) => {
    e.preventDefault();
    if (!title || !body) {
      setError('Please fill in all fields.');
      return;
    }

    try {
      await axios.put(`${API_BASE_URL}/Content/${editingId}`, {
        title,
        body,
        createdBy: user.username,
      });

      setEditingId(null);
      setTitle('');
      setBody('');
      setToastType('success');
      setSuccess('Content updated successfully!');
      fetchContent();
    } catch (err) {
      setError(err.response?.data?.message || 'Failed to update content.');
    }
  };

  const handleDelete = async (id) => {
    try {
      await axios.delete(`${API_BASE_URL}/Content/${id}`);
      fetchContent();
      setToastType('delete'); // Set type to delete for red toast
      setSuccess('Content deleted successfully!');
    } catch (err) {
      setError('Delete failed');
    }
  };

  const confirmDelete = (id) => {
    setDeleteItemId(id);
    setShowDeleteModal(true);
  };

  const cancelDelete = () => {
    setDeleteItemId(null);
    setShowDeleteModal(false);
  };

  const handleCancel = () => {
    setEditingId(null);
    setTitle('');
    setBody('');
    setError('');
    setSuccess('');
    setShowCreateForm(false);
  };

  return (
    <div className="content-container">
      <h2>Content</h2>

      {/* Toast Container */}
      <div className="toast-container">
        {success && (
          <div className={`toast ${toastType === 'delete' ? 'delete' : 'success'}`}>
            {success}
          </div>
        )}
        {error && <div className="toast error">{error}</div>}
      </div>

      {/* Unified Search Box */}
      <div style={{ marginBottom: '15px' }}>
        <input
          type="text"
          placeholder="Search by title or creator..."
          value={search}
          onChange={(e) => {
            setSearch(e.target.value);
            setPage(1);
          }}
          style={{ padding: '8px', width: '300px' }}
        />
      </div>

      {!showCreateForm && editingId === null && canCreate && (
        <button className="create-btn" onClick={() => setShowCreateForm(true)}>
          Create Content
        </button>
      )}

      {showCreateForm && (
        <div className="content-form-modal">
          <form className="content-form" onSubmit={handleCreate}>
            <h3>Create New Content</h3>
            <input
              type="text"
              placeholder="Title"
              value={title}
              onChange={(e) => setTitle(e.target.value)}
              required
            />
            <textarea
              placeholder="Body"
              value={body}
              onChange={(e) => setBody(e.target.value)}
              required
            />
            <div className="form-actions">
              <button type="submit">Submit</button>
              <button type="button" onClick={handleCancel}>
                Cancel
              </button>
            </div>
          </form>
        </div>
      )}

      <div className="content-list">
        {contentList.length === 0 ? (
          <p>No content available.</p>
        ) : (
          contentList.map((item) => (
            <div key={item.id} className="content-item">
              {editingId === item.id ? (
                <form onSubmit={handleUpdate} className="content-form">
                  <input
                    type="text"
                    value={title}
                    onChange={(e) => setTitle(e.target.value)}
                    required
                  />
                  <textarea
                    value={body}
                    onChange={(e) => setBody(e.target.value)}
                    required
                  />
                  <div className="form-actions">
                    <button type="submit">Save</button>
                    <button type="button" onClick={handleCancel}>
                      Cancel
                    </button>
                  </div>
                </form>
              ) : (
                <>
                  <h4>{item.title}</h4>
                  <p>{item.body}</p>
                  <div style={{ marginTop: '8px', marginBottom: '10px' }}>
                    <small>
                      Created by: <strong>{item.createdBy}</strong>
                    </small>
                  </div>
                  {(canEdit || canDelete) && (
                    <div style={{ display: 'flex', gap: '10px' }}>
                      {canEdit && (
                        <button className="create-btn" onClick={() => handleEdit(item)}>
                          Edit
                        </button>
                      )}
                      {canDelete && (
                        <button className="delete-btn" onClick={() => confirmDelete(item.id)}>
                          Delete
                        </button>
                      )}
                    </div>
                  )}
                </>
              )}
            </div>
          ))
        )}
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

      {/* Delete Modal */}
      {showDeleteModal && (
        <div className="modal-overlay">
          <div className="modal">
            <h3>Confirm Deletion</h3>
            <div className="form-actions">
              <button
                className="delete-btn"
                onClick={() => {
                  handleDelete(deleteItemId);
                  cancelDelete();
                }}
              >
                Yes, Delete
              </button>
              <button className="create-btn" onClick={cancelDelete}>
                Cancel
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
};

export default ContentPage;
