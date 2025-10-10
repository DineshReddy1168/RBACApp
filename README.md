# RBAC Content Management App

A **Role-Based Access Control (RBAC)** application featuring a **React frontend** and a **.NET Core Web API backend**, built to manage users and content with fine-grained permission levels.

---

## Features
- **User Authentication & Authorization** (JWT-based)
- **RBAC** with three roles:
  - **Viewer**: Can view content only
  - **Editor**: Can view, create, and edit content
  - **Admin**: Full access, including user management and content deletion
- **User Management** with role assignment
- **New Features**
    - Added Search and Pagination functionality
---

## Technologies Used
### Frontend

- [React](https://reactjs.org/) (Hooks, Context API)
- [Axios](https://axios-http.com/)
- [React Router](https://reactrouter.com/)
- CSS

### Backend

- [.NET Core Web API](https://dotnet.microsoft.com/)
- Entity Framework Core
- JWT-based Authentication
- Role-based Authorization
- SQL Server (or any compatible DB)

---
## Getting Started

### Prerequisites

- Node.js >= 14.x
- npm or yarn
- .NET SDK (6.0+ recommended)
- SQL Server (or compatible)
- Postman or Swagger (optional for API testing)

---

## Installation

### Backend Setup

1. Clone the repository:

   ```bash
   git clone https://github.com/DineshReddy1168/RBACApp.git
   cd RBACApp/Backend/Role-Based Access Control System
   
2. Configure your database connection string in appsettings.json

3. Run Entity Framework migrations:
   
    ```bash
    dotnet ef database update
    
4. Run the backend:

   ```bash
   dotnet run

API will run on: https://localhost:7103 (or your configured port)

### Frontend Setup

1. Open a new terminal

   ```bash
   cd RBACApp/Frontend/rolebasedapp

2. Install dependencies

   ```bash
   npm install
   # or
   yarn install
  
3. Configure the API base URL in src/context/AuthContext.js

4. Start the React app:

   ```bash
   npm start
   # or
   yarn start
  
App will run at: http://localhost:3000

