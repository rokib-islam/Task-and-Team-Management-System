# Task and Team Management System

A comprehensive task and team management system built with .NET 8 Web API, featuring JWT-based authentication and role-based access control.

## 🏗️ System Architecture

### Entities

#### User
- **Id**: Unique identifier
- **FullName**: User's full name
- **Email**: User's email address (unique)
- **Role**: User role (Admin/Manager/Employee)
- **Password**: User's password (stored as plain text)
- **CreatedAt/UpdatedAt**: Timestamps

#### Team
- **Id**: Unique identifier
- **Name**: Team name
- **Description**: Team description
- **CreatedAt/UpdatedAt**: Timestamps

#### Task
- **Id**: Unique identifier
- **Title**: Task title
- **Description**: Task description
- **Status**: Task status (Todo/InProgress/Done)
- **AssignedToId**: Foreign key to User (nullable)
- **CreatedById**: Foreign key to User (creator)
- **TeamId**: Foreign key to Team (nullable)
- **DueDate**: Optional due date
- **CompletedAt**: Completion timestamp
- **CreatedAt/UpdatedAt**: Timestamps

#### TeamMember
- **Id**: Unique identifier
- **TeamId**: Foreign key to Team
- **UserId**: Foreign key to User
- **JoinedAt**: When user joined the team

## 🔐 Authentication & Authorization

### JWT-Based Authentication
- Token-based authentication using JWT
- 24-hour token expiration
- Secure token generation with custom claims

### Role-Based Access Control
- **Admin**: Full system access
- **Manager**: Can manage teams and assign tasks
- **Employee**: Can view and update assigned tasks

### Default Users
The system comes with pre-configured default users for testing:

| Role | Email | Password |
|------|-------|----------|
| Admin | admin@demo.com | Admin123! |
| Manager | manager@demo.com | Manager123! |
| Employee | employee@demo.com | Employee123! |

## 📁 Project Structure

```
Task and Team Management System/
├── Attributes/
│   └── AuthorizeRoleAttribute.cs      # Custom authorization attribute
├── Controllers/
│   ├── AuthController.cs              # Authentication endpoints
│   └── UsersController.cs             # User management endpoints
├── Data/
│   └── ApplicationDbContext.cs        # Entity Framework DbContext
├── DTOs/
│   ├── LoginRequest.cs                # Login request model
│   └── LoginResponse.cs               # Login response model
├── Enums/
│   ├── UserRole.cs                    # User role enumeration
│   └── TaskStatus.cs                  # Task status enumeration
├── Middleware/
│   └── GlobalErrorHandlingMiddleware.cs # Global error handling
├── Models/
│   ├── User.cs                        # User entity
│   ├── Team.cs                        # Team entity
│   ├── Task.cs                        # Task entity
│   └── TeamMember.cs                  # Team membership entity
├── Services/
│   ├── IAuthService.cs                # Authentication service interface
│   ├── AuthService.cs                 # Authentication service implementation
│   ├── ICurrentUserService.cs         # Current user service interface
│   └── CurrentUserService.cs          # Current user service implementation
├── Program.cs                         # Application configuration
└── appsettings.json                   # Configuration settings
```

## 🚀 Features Implemented

### ✅ Core Entities
- User, Team, Task, and TeamMember models with proper relationships
- Entity Framework Core integration with SQL Server
- Data annotations for validation

### ✅ Authentication System
- JWT token generation and validation
- Plain text password storage
- Secure authentication endpoints
- Token-based authorization

### ✅ Role-Based Access Control
- Custom authorization attributes
- Role-specific endpoint access
- Current user context service
- Claims-based authorization

### ✅ Global Error Handling
- Centralized error handling middleware
- Consistent error response format
- Proper HTTP status codes
- Error logging

### ✅ API Documentation
- Swagger/OpenAPI integration
- JWT authentication in Swagger UI
- Comprehensive API documentation

## 🔧 Configuration

### Database Connection
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=TaskManagementDB;Trusted_Connection=true;MultipleActiveResultSets=true"
  }
}
```

### JWT Settings
```json
{
  "JwtSettings": {
    "SecretKey": "TaskManagementSecretKeyForJWTTokenGeneration123456789",
    "Issuer": "TaskManagementSystem",
    "Audience": "TaskManagementUsers",
    "ExpirationInHours": 24
  }
}
```

## 📚 Available Endpoints

### Authentication
- `POST /api/auth/login` - User login
- `GET /api/auth/test-default-users` - Get default user credentials

### Users
- `GET /api/users` - Get all users (Admin/Manager only)
- `GET /api/users/profile` - Get current user profile
- `GET /api/users/admin-only` - Admin only endpoint
- `GET /api/users/manager-only` - Manager and Admin only endpoint

## 🛠️ Next Steps

This structure provides the foundation for:
1. Task CRUD operations
2. Team management
3. Task assignment workflows
4. User management
5. Dashboard and reporting
6. Real-time notifications

The system is ready for API development and can be extended with additional features as needed.

## 🔒 Security Features

- Plain text password storage
- JWT token-based authentication
- Role-based authorization
- Global error handling (prevents information leakage)
- Input validation
- SQL injection protection through Entity Framework

## 📦 Dependencies

- Microsoft.EntityFrameworkCore (8.0.0)
- Microsoft.EntityFrameworkCore.SqlServer (8.0.0)
- Microsoft.AspNetCore.Authentication.JwtBearer (8.0.0)
- Swashbuckle.AspNetCore (6.6.2)
