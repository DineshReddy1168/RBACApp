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

  const [showDeleteModal, setShowDeleteModal] = useState(false);
  const [deleteItemId, setDeleteItemId] = useState(null);

  const isAdmin = user?.roles?.includes('Admin');
  const isEditor = user?.roles?.includes('Editor');
  const isViewer = user?.roles?.includes('Viewer');

  useEffect(() => {
    fetchContent();
  }, []);

  const fetchContent = async () => {
    try {
      const res = await axios.get(`${API_BASE_URL}/Content`);
      setContentList(res.data);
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

      setSuccess('Content created successfully!');
      setTitle('');
      setBody('');
      setShowCreateForm(false);
      fetchContent();
    } catch (err) {
      setError(err.response?.data?.message || 'Failed to create content.');
      console.error(err);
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
      fetchContent();
      setSuccess('Content updated successfully!');
      setError('');
    } catch (err) {
      setError(err.response?.data?.message || 'Failed to update content.');
      console.error('Update error:', err);
    }
  };

  const handleDelete = async (id) => {
    try {
      await axios.delete(`${API_BASE_URL}/Content/${id}`);
      fetchContent();
      setSuccess('Content deleted successfully!');
    } catch (err) {
      setError('Delete failed');
      console.error(err);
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

  const canCreate = isAdmin || isEditor;
  const canEdit = isAdmin || isEditor;
  const canDelete = isAdmin;

  return (
    <div className="content-container">
      <h2>Content</h2>

      {error && <p className="error-message">{error}</p>}
      {success && <p className="success-message">{success}</p>}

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
          <p>No content available yet.</p>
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
                  <div>
                    <h4>{item.title}</h4>
                    <p>{item.body}</p>
                    <small>
                      Created by: <b>{item.createdBy}</b>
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

      {showDeleteModal && (
        <div className="modal-overlay">
          <div className="modal">
            <h3>Are you sure you want to delete this content?</h3>
            <div className="form-actions" style={{ justifyContent: 'center', gap: '15px' }}>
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
