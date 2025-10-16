# FU News Management System - Razor Pages Frontend

This is the frontend Razor Pages application for the FU News Management System, designed to work with the existing Web API backend.

## Project Structure

```
FUNews.RpWeb/
├─ appsettings.json                 # Application configuration
├─ Program.cs                       # Application startup and configuration
├─ Services/
│  ├─ ApiClient.cs                  # HTTP client service for API communication
│  └─ HttpResponseMessageExtensions.cs  # Extension methods for HTTP responses
├─ Models/
│  ├─ NewsArticleVM.cs              # News article view models
│  ├─ CreateNewsDTO.cs              # DTOs for creating news articles
│  ├─ CategoryVM.cs                 # Category view models
│  ├─ TagVM.cs                      # Tag view models
│  └─ SystemAccountVM.cs            # System account view models
├─ Pages/
│  ├─ Public/
│  │  ├─ Index.cshtml               # Public news viewing page
│  │  └─ Index.cshtml.cs            # Public page code-behind
│  ├─ NewsArticles/
│  │  ├─ Index.cshtml               # News articles management list
│  │  ├─ Index.cshtml.cs            # News articles list code-behind
│  │  ├─ Create.cshtml              # Create new news article
│  │  ├─ Create.cshtml.cs           # Create page code-behind
│  │  ├─ Edit.cshtml                # Edit existing news article
│  │  ├─ Edit.cshtml.cs             # Edit page code-behind
│  │  ├─ Details.cshtml             # View news article details
│  │  ├─ Details.cshtml.cs          # Details page code-behind
│  │  ├─ Delete.cshtml              # Delete news article confirmation
│  │  └─ Delete.cshtml.cs           # Delete page code-behind
│  ├─ Auth/
│  │  ├─ Login.cshtml               # User login page
│  │  ├─ Login.cshtml.cs            # Login page code-behind
│  │  ├─ Logout.cshtml              # User logout page
│  │  ├─ Logout.cshtml.cs           # Logout page code-behind
│  │  ├─ AccessDenied.cshtml        # Access denied page
│  │  └─ AccessDenied.cshtml.cs     # Access denied code-behind
│  ├─ Admin/
│  │  ├─ Dashboard.cshtml           # Admin dashboard
│  │  └─ Dashboard.cshtml.cs        # Admin dashboard code-behind
│  ├─ Staff/
│  │  ├─ Dashboard.cshtml           # Staff dashboard
│  │  └─ Dashboard.cshtml.cs        # Staff dashboard code-behind
│  └─ Shared/
│     ├─ _Layout.cshtml              # Main layout template
│     ├─ _ViewImports.cshtml         # Global view imports
│     ├─ _ViewStart.cshtml           # View start configuration
│     └─ _ValidationScriptsPartial.cshtml  # Client-side validation scripts
```

## Features

### Public Features

- **Public News Viewing**: View active news articles without authentication
- **Search Functionality**: Search news articles by title
- **Responsive Design**: Mobile-friendly interface using Bootstrap 5
- **Article Details**: View full article content, tags, and metadata

### Authentication & Authorization

- **Cookie-based Authentication**: Secure encrypted cookies for user authentication
- **Role-based Access Control**: Admin (0), Staff (1), and Lecturer (2) roles
- **Cookie Management**: 8-hour cookie expiration with automatic cleanup
- **Default Admin Account**:
  - Email: `admin@FUNewsManagementSystem.org`
  - Password: `@@abc123@@`

### Admin Features (Role: Admin)

- **Account Management**: CRUD operations for system accounts
- **Dashboard**: Overview of system statistics
- **Reports**: Generate reports by date range
- **Full Access**: Access to all news articles and categories

### Staff Features (Role: Staff)

- **News Article Management**: Create, read, update, delete news articles
- **Category Management**: Manage news categories
- **Tag Management**: Manage article tags
- **Profile Management**: Update personal profile information
- **Article History**: View articles created by the user

### Lecturer Features (Role: Lecturer)

- **Same as Guest**: Identical view to non-logged-in users
- **Public Interface**: Full-width layout without sidebar
- **Read-Only Access**: Can only view active news articles
- **No Management**: Cannot create, edit, or delete content

### News Article Management

- **CRUD Operations**: Full create, read, update, delete functionality
- **Rich Content**: Support for long-form content with proper formatting
- **Category Assignment**: Assign articles to categories
- **Tag System**: Multiple tags per article
- **Status Management**: Active/inactive article status
- **Search & Filter**: Advanced filtering by status, category, and keywords
- **Pagination**: Efficient handling of large article lists

## Technical Implementation

### Architecture

- **3-Layer Architecture**: Presentation, Business Logic, Data Access
- **Repository Pattern**: Clean separation of data access logic
- **Singleton Pattern**: Service registration and dependency injection
- **Razor Pages**: Server-side rendering with code-behind files

### Technologies Used

- **ASP.NET Core 8.0**: Web framework with built-in session support
- **Razor Pages**: UI framework
- **Bootstrap 5**: CSS framework
- **Font Awesome**: Icon library
- **jQuery**: JavaScript library
- **jQuery Validation**: Client-side validation
- **Newtonsoft.Json**: JSON serialization

### API Integration

- **HTTP Client**: Configured HttpClient for API communication
- **JSON Serialization**: Automatic serialization/deserialization
- **Error Handling**: Comprehensive error handling and user feedback
- **Async/Await**: Asynchronous programming patterns

## Configuration

### appsettings.json

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ApiSettings": {
    "BaseUrl": "http://localhost:7000/api",
    "AdminEmail": "admin@FUNewsManagementSystem.org",
    "AdminPassword": "@@abc123@@"
  }
}
```

### API Endpoints

The application integrates with the following API endpoints:

- `/api/NewsArticles` - News article management
- `/api/Categories` - Category management
- `/api/Tags` - Tag management
- `/api/SystemAccounts` - Account management and authentication

## Getting Started

### Prerequisites

- .NET 8.0 SDK
- Visual Studio 2022 or VS Code
- Running FU News Management API backend

### Installation

1. Clone the repository
2. Navigate to the project directory
3. Update `appsettings.json` with correct API URL
4. Restore packages: `dotnet restore`
5. Build the project: `dotnet build`
6. Run the application: `dotnet run`

### Default Login Credentials

- **Admin Account**:
  - Email: `admin@FUNewsManagementSystem.org`
  - Password: `@@abc123@@`

## Usage

### For Public Users

1. Navigate to the home page
2. Browse active news articles
3. Use search functionality to find specific articles
4. Click "Read More" to view full article details

### For Staff Users

1. Login with staff credentials
2. Access the Staff Dashboard
3. Create and manage news articles
4. Manage categories and tags
5. Update personal profile

### For Lecturer Users

1. Login with lecturer credentials
2. See identical interface to guest users
3. Full-width layout (no sidebar)
4. Can only view active news articles
5. No management capabilities

### For Admin Users

1. Login with admin credentials
2. Access the Admin Dashboard
3. Manage system accounts
4. Generate reports
5. Full access to all system features

## Security Features

- **Authentication**: Cookie-based authentication with encryption
- **Authorization**: Role-based access control
- **Input Validation**: Server-side and client-side validation
- **XSS Protection**: Built-in ASP.NET Core protection
- **CSRF Protection**: Anti-forgery tokens
- **Secure Cookies**: HTTP-only encrypted cookies

## Error Handling

- **Global Error Handling**: Centralized error management
- **User-Friendly Messages**: Clear error messages for users
- **Logging**: Comprehensive logging for debugging
- **Validation**: Data validation at multiple levels

## Future Enhancements

- **File Upload**: Support for image uploads
- **Rich Text Editor**: WYSIWYG editor for content creation
- **Email Notifications**: Notification system for article updates
- **Advanced Reporting**: More detailed analytics and reports
- **API Rate Limiting**: Protection against abuse
- **Caching**: Performance optimization with caching

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Test thoroughly
5. Submit a pull request

## License

This project is part of the FU News Management System assignment and is for educational purposes.
