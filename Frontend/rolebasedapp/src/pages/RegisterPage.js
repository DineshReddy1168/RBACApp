import React, { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import axios from 'axios';
import { useAuth } from '../context/AuthContext';

const RegisterPage = () => {
  const [username, setUsername] = useState('');
  const [password, setPassword] = useState('');
  const [role, setRole] = useState('Viewer'); 
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');
  const { API_BASE_URL } = useAuth();
  const navigate = useNavigate();


  const availableRoles = ['Viewer']; 

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError('');
    setSuccess('');
    
   
    if (!username || !password) {
      setError('Please enter a username and password.');
      return;
    }

    try {
      await axios.post(`${API_BASE_URL}/Auth/register`, { 
        username, 
        password, 

        role 
      });

      setSuccess('Registration successful! Please login.');
    
      setUsername('');
      setPassword('');

      setTimeout(() => navigate('/login'), 2000);

    } catch (err) {
     
      let errorMessage = 'Registration failed.';
      
      if (err.response) {
        errorMessage = err.response.data?.message || `Error: ${err.response.statusText}`;
      } else if (err.request) {
        errorMessage = 'Server unreachable. Check your API URL and CORS configuration.';
      } else {
       
        errorMessage = err.message;
      }
      
      setError(errorMessage);
      console.error("Registration Error Details:", err);
    }
  };

  return (
    <div className="auth-form-container">
      <h2>Register</h2>
      <form onSubmit={handleSubmit}>
        <input 
          type="text" 
          placeholder="Username" 
          value={username} 
          onChange={(e) => setUsername(e.target.value)} 
          required 
        />
        <input 
          type="password" 
          placeholder="Password" 
          value={password} 
          onChange={(e) => setPassword(e.target.value)} 
          required 
        />

        <select value={role} onChange={(e) => setRole(e.target.value)} disabled={availableRoles.length === 1}>
          {availableRoles.map(r => <option key={r} value={r}>{r}</option>)}
        </select>
        <button type="submit">Register</button>
      </form>
      {error && <p className="error-message">{error}</p>}
      {success && <p className="success-message">{success}</p>}
    </div>
  );
};

export default RegisterPage;