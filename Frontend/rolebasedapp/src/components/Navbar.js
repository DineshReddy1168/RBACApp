import React from 'react';
import { Link } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

const Navbar = () => {
  const { user, logout, hasRole } = useAuth();

  return (
    <nav className="navbar">
      <Link to="/" className="nav-title">RBAC App</Link>
      <div className="nav-links">
        {user && <Link to="/content">Content</Link>}
        
        {hasRole('Admin') && <Link to="/admin">User Management</Link>}
        
        {user ? (
          <>
            <span className="user-info">Logged in as: {user.username} ({user.roles.join(', ')})</span>
            <button onClick={logout} className="logout-btn">Logout</button>
          </>
        ) : (
          <Link to="/login">Login</Link>
        )}
      </div>
    </nav>
  );
};

export default Navbar;