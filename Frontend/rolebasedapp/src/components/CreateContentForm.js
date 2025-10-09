import React, { useState } from 'react';
import axios from 'axios';
import { useAuth } from '../context/AuthContext';

const CreateContentForm = ({ onContentCreated, onCancel }) => {
  const [title, setTitle] = useState('');
  const [body, setBody] = useState('');
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');
  const { API_BASE_URL } = useAuth();

  const handleSubmit = async (e) => {
    e.preventDefault();
    setLoading(true);
    setError('');

    try {
      await axios.post(`${API_BASE_URL}/Content`, { 
        title: title, 
        body: body 
      });
      
      onContentCreated(); 
      onCancel();      

    } catch (err) {
      
      const message = err.response?.data?.message || 'Creation failed. Check if you have Admin/Editor role.';
      setError(message);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="content-form-modal">
      <form onSubmit={handleSubmit} className="content-form">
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
          <button type="submit" disabled={loading}>
            {loading ? 'Creating...' : 'Create'}
          </button>
          <button type="button" onClick={onCancel} disabled={loading}>
            Cancel
          </button>
        </div>
        {error && <p className="error-message">{error}</p>}
      </form>
    </div>
  );
};

export default CreateContentForm;