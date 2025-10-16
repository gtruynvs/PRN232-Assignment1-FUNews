# FU News Management System - Frontend Web Application

## Overview

This is the frontend web application for the FU News Management System, built with ASP.NET Core MVC. It provides a comprehensive interface for managing news articles, categories, tags, and user accounts with role-based access control.

## Features

### 🔐 Authentication & Authorization

- **Role-based access control** (Admin, Staff, Public)
- **Session-based authentication** with secure token management
- **Default admin account**: admin@FUNewsManagementSystem.org / @@abc123@@
- **Automatic role-based navigation** and feature access

### 👥 Admin Features

- **Account Management**: Full CRUD operations for system accounts
- **Dashboard**: Statistics overview (total accounts, news articles, active news)
- **Reports**: Generate reports by date range with sorting
- **User Management**: Create, update, delete user accounts
- **Role Assignment**: Assign different roles to users

### 🛠️ Staff Features

- **Category Management**: Full CRUD operations for news categories
- **News Article Management**: Create, read, update, delete news articles
- **Tag Management**: Manage tags for news articles
- **Profile Management**: Update personal profile information
- **My News**: View and manage own news articles
- **Dashboard**: Personal statistics and quick access

### 🌐 Public Features

- **News Viewing**: Browse active news articles (no authentication required)
- **Search Functionality**: Search news by keywords
- **News Details**: View full news article content
- **Responsive Design**: Mobile-friendly interface

## Technical Architecture

### 🏗️ Project Structure

```
FUNewsManagementWeb/
├── Controllers/          # MVC Controllers
│   ├── AuthController.cs     # Authentication & Login
│   ├── HomeController.cs     # Public news display
│   ├── AdminController.cs    # Admin functionality
│   └── StaffController.cs    # Staff functionality
├── Models/              # ViewModels and DTOs
│   ├── LoginViewModel.cs
│   ├── UserSession.cs
│   ├── NewsArticleViewModel.cs
│   ├── CategoryViewModel.cs
│   ├── TagViewModel.cs
│   └── SystemAccountViewModel.cs
├── Services/            # API Integration Services
│   ├── ApiService.cs        # Base API service
│   ├── NewsService.cs       # News API operations
│   ├── CategoryService.cs   # Category API operations
│   ├── TagService.cs        # Tag API operations
│   └── AccountService.cs    # Account API operations
├── Views/               # Razor Views
│   ├── Shared/
│   │   └── _Layout.cshtml   # Main layout with navigation
│   ├── Auth/
│   │   └── Login.cshtml     # Login page
│   └── Home/
│       └── PublicIndex.cshtml # Public news display
└── wwwroot/             # Static files (CSS, JS, images)
```

### 🔧 Technology Stack

- **Framework**: ASP.NET Core 9.0 MVC
- **UI Framework**: Bootstrap 5 with Font Awesome icons
- **Authentication**: Session-based with JWT token support
- **API Integration**: HTTP Client with JSON serialization
- **Validation**: Data Annotations with client-side validation
- **Responsive Design**: Mobile-first approach

### 🌐 API Integration

- **Base URL**: https://localhost:7000 (configurable)
- **Authentication**: Bearer token authentication
- **Error Handling**: Comprehensive error handling and user feedback
- **Session Management**: Secure session storage for user data

## Getting Started

### Prerequisites

- .NET 9.0 SDK
- Visual Studio 2022 or VS Code
- Running FU News Management API (https://localhost:7000)

### Installation & Setup

1. **Clone/Download the project**

   ```bash
   cd "D:\UNIVERSITY\Sem8\PRN232\CODE\FUNewsManagementSystem-A1-TruyenVNG - Copy\FUNewsManagementWeb"
   ```

2. **Restore packages**

   ```bash
   dotnet restore
   ```

3. **Configure API settings**

   - Update `appsettings.json` if API URL is different
   - Ensure API is running on the configured URL

4. **Run the application**

   ```bash
   dotnet run
   ```

5. **Access the application**
   - Open browser to: `https://localhost:5001` or `http://localhost:5000`
   - Default admin login: admin@FUNewsManagementSystem.org / @@abc123@@

## Usage Guide

### 🔑 Login Process

1. Navigate to the login page
2. Enter email and password
3. System automatically redirects based on user role:
   - **Admin** → Admin Dashboard
   - **Staff** → Staff Dashboard
   - **Invalid** → Error message

### 👨‍💼 Admin Workflow

1. **Dashboard**: View system statistics
2. **Manage Accounts**:
   - Create new user accounts
   - Edit existing accounts
   - Delete accounts (if not associated with news)
3. **Reports**: Generate date-range reports
4. **Logout**: Secure session termination

### 👩‍💻 Staff Workflow

1. **Dashboard**: View personal statistics
2. **Manage Categories**:
   - Create/edit/delete categories
   - Hierarchical category support
3. **Manage News**:
   - Create news articles with tags
   - Edit existing articles
   - Delete articles
4. **My News**: View own articles
5. **Profile**: Update personal information

### 🌍 Public Access

1. **Browse News**: View all active news articles
2. **Search**: Use search functionality
3. **Read Details**: Click to read full articles
4. **No Login Required**: Public access to news content

## Key Features Implementation

### ✅ CRUD Operations

- **Create**: Modal dialogs for data entry
- **Read**: List views with pagination
- **Update**: Edit forms with validation
- **Delete**: Confirmation dialogs

### ✅ Search Functionality

- **Global Search**: Search across all news articles
- **Category Search**: Filter by categories
- **Tag Search**: Filter by tags
- **Date Range**: Filter by creation date

### ✅ Role-Based Access

- **Admin Role (0)**: Full system access
- **Staff Role (1)**: Content management access
- **Public**: Read-only news access

### ✅ Responsive Design

- **Mobile-First**: Optimized for all devices
- **Bootstrap 5**: Modern UI components
- **Font Awesome**: Professional icons
- **Custom CSS**: Enhanced styling

## Configuration

### API Settings

```json
{
  "ApiSettings": {
    "BaseUrl": "https://localhost:7000"
  },
  "AdminAccount": {
    "Email": "admin@FUNewsManagementSystem.org",
    "Password": "@@abc123@@"
  }
}
```

### Session Configuration

- **Timeout**: 30 minutes
- **Security**: HTTP-only cookies
- **Storage**: In-memory cache

## Security Features

### 🔒 Authentication

- **Session-based**: Secure session management
- **Token Support**: JWT token integration ready
- **Role Validation**: Server-side role checking
- **Auto-logout**: Session timeout handling

### 🛡️ Authorization

- **Controller Level**: Role-based action filtering
- **View Level**: UI element visibility control
- **API Level**: Secure API communication

### 🔐 Data Protection

- **Input Validation**: Client and server-side validation
- **XSS Protection**: Razor view engine protection
- **CSRF Protection**: Anti-forgery tokens
- **Secure Headers**: Security headers configuration

## Error Handling

### 🚨 User-Friendly Messages

- **Success Messages**: Green alerts for successful operations
- **Error Messages**: Red alerts for errors
- **Validation Errors**: Field-specific error messages
- **API Errors**: Graceful API error handling

### 🔧 Technical Error Handling

- **Try-Catch Blocks**: Comprehensive error catching
- **Logging**: Error logging for debugging
- **Fallback UI**: Graceful degradation
- **User Feedback**: Clear error communication

## Future Enhancements

### 🚀 Planned Features

- **Real-time Notifications**: SignalR integration
- **File Upload**: Image and document support
- **Advanced Search**: Elasticsearch integration
- **Email Notifications**: SMTP integration
- **Audit Logging**: User action tracking
- **API Caching**: Redis cache integration

### 📱 Mobile App

- **React Native**: Mobile application
- **API Integration**: Same backend API
- **Push Notifications**: Mobile notifications

## Troubleshooting

### Common Issues

1. **API Connection Error**

   - Check if API is running on correct port
   - Verify API URL in appsettings.json
   - Check network connectivity

2. **Login Issues**

   - Verify admin credentials
   - Check session configuration
   - Clear browser cache

3. **Permission Errors**
   - Verify user role assignment
   - Check controller authorization
   - Review session data

### Debug Mode

- Enable detailed error pages in development
- Check browser console for JavaScript errors
- Review server logs for API errors

## Support

For technical support or questions:

- Check the API documentation
- Review error logs
- Contact system administrator

---

**FU News Management System Frontend** - Built with ❤️ using ASP.NET Core MVC
