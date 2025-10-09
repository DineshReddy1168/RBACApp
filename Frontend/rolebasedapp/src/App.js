import React from 'react';
import { BrowserRouter as Router, Routes, Route } from 'react-router-dom';
import { AuthProvider } from './context/AuthContext';
import Navbar from './components/Navbar';
import PrivateRoute from './components/PrivateRoute';
import LoginPage from './pages/LoginPage';
import RegisterPage from './pages/RegisterPage';
import ContentPage from './pages/ContentPage';
import AdminPage from './pages/AdminPage';
import './App.css'; 

function App() {
  return (
    <Router>
      <AuthProvider>
        <Navbar />
        <div className="main-content">
          <Routes>
            <Route path="/" element={<h2>Welcome! Please log in.</h2>} />
            <Route path="/login" element={<LoginPage />} />
            <Route path="/register" element={<RegisterPage />} />
            <Route path="/unauthorized" element={<h2>Unauthorized Access!</h2>} />

            {/* Private Routes - Only Logged-in Users */}
            <Route element={<PrivateRoute />}>
              <Route path="/content" element={<ContentPage />} />
            </Route>

            {/* Role-Specific Private Routes (Route Guarding) */}
            <Route element={<PrivateRoute allowedRoles={['Admin']} />}>
              <Route path="/admin" element={<AdminPage />} />
            </Route>
            
          </Routes>
        </div>
      </AuthProvider>
    </Router>
  );
}

export default App;