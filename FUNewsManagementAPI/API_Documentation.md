# FU News Management API Documentation

## Overview

This is a comprehensive REST API for managing news articles, categories, tags, and system accounts. The API follows RESTful conventions and provides full CRUD operations for all entities.

## Base URL

```
https://localhost:7000/api
```

## Authentication

Currently, the API uses basic authentication. In production, implement JWT tokens for secure authentication.

## API Endpoints

### Categories API (`/api/categories`)

#### Get All Categories

- **GET** `/api/categories`
- **Description**: Retrieve all categories
- **Response**: Array of CategoryDTO objects

#### Get Category by ID

- **GET** `/api/categories/{id}`
- **Description**: Retrieve a specific category by ID
- **Parameters**: `id` (short) - Category ID
- **Response**: CategoryDTO object

#### Create Category

- **POST** `/api/categories`
- **Description**: Create a new category
- **Request Body**: CreateCategoryDTO
- **Response**: Created CategoryDTO object

#### Update Category

- **PUT** `/api/categories/{id}`
- **Description**: Update an existing category
- **Parameters**: `id` (short) - Category ID
- **Request Body**: UpdateCategoryDTO
- **Response**: No content (204)

#### Delete Category

- **DELETE** `/api/categories/{id}`
- **Description**: Delete a category
- **Parameters**: `id` (short) - Category ID
- **Response**: No content (204)

#### Search Categories

- **GET** `/api/categories/search?keyword={keyword}`
- **Description**: Search categories by name
- **Parameters**: `keyword` (string) - Search term
- **Response**: Array of CategoryDTO objects

#### Get Child Categories

- **GET** `/api/categories/{id}/children`
- **Description**: Get child categories of a parent category
- **Parameters**: `id` (short) - Parent category ID
- **Response**: Array of CategoryDTO objects

### News Articles API (`/api/newsarticles`)

#### Get All News Articles

- **GET** `/api/newsarticles?includeInactive={bool}`
- **Description**: Retrieve all news articles
- **Parameters**: `includeInactive` (bool, optional) - Include inactive articles
- **Response**: Array of NewsArticleDTO objects

#### Get News Article by ID

- **GET** `/api/newsarticles/{id}`
- **Description**: Retrieve a specific news article by ID
- **Parameters**: `id` (string) - News article ID
- **Response**: NewsArticleDTO object

#### Create News Article

- **POST** `/api/newsarticles`
- **Description**: Create a new news article
- **Request Body**: CreateNewsArticleDTO
- **Response**: Created NewsArticleDTO object

#### Update News Article

- **PUT** `/api/newsarticles/{id}`
- **Description**: Update an existing news article
- **Parameters**: `id` (string) - News article ID
- **Request Body**: UpdateNewsArticleDTO
- **Response**: No content (204)

#### Delete News Article

- **DELETE** `/api/newsarticles/{id}`
- **Description**: Delete a news article
- **Parameters**: `id` (string) - News article ID
- **Response**: No content (204)

#### Search News Articles

- **GET** `/api/newsarticles/search?keyword={keyword}`
- **Description**: Search news articles by title
- **Parameters**: `keyword` (string) - Search term
- **Response**: Array of NewsArticleDTO objects

#### Get News Articles by Author

- **GET** `/api/newsarticles/author/{authorId}`
- **Description**: Get news articles by author ID
- **Parameters**: `authorId` (short) - Author ID
- **Response**: Array of NewsArticleDTO objects

#### Get News Articles by Date Range

- **GET** `/api/newsarticles/date-range?startDate={date}&endDate={date}`
- **Description**: Get news articles within a date range
- **Parameters**:
  - `startDate` (DateTime) - Start date
  - `endDate` (DateTime) - End date
- **Response**: Array of NewsArticleDTO objects

#### Get Active News Articles

- **GET** `/api/newsarticles/active`
- **Description**: Get only active news articles
- **Response**: Array of NewsArticleDTO objects

### Tags API (`/api/tags`)

#### Get All Tags

- **GET** `/api/tags`
- **Description**: Retrieve all tags
- **Response**: Array of TagDTO objects

#### Get Tag by ID

- **GET** `/api/tags/{id}`
- **Description**: Retrieve a specific tag by ID
- **Parameters**: `id` (int) - Tag ID
- **Response**: TagDTO object

#### Create Tag

- **POST** `/api/tags`
- **Description**: Create a new tag
- **Request Body**: CreateTagDTO
- **Response**: Created TagDTO object

#### Update Tag

- **PUT** `/api/tags/{id}`
- **Description**: Update an existing tag
- **Parameters**: `id` (int) - Tag ID
- **Request Body**: UpdateTagDTO
- **Response**: No content (204)

#### Delete Tag

- **DELETE** `/api/tags/{id}`
- **Description**: Delete a tag
- **Parameters**: `id` (int) - Tag ID
- **Response**: No content (204)

#### Search Tags

- **GET** `/api/tags/search?keyword={keyword}`
- **Description**: Search tags by name
- **Parameters**: `keyword` (string) - Search term
- **Response**: Array of TagDTO objects

### System Accounts API (`/api/systemaccounts`)

#### Get All System Accounts

- **GET** `/api/systemaccounts`
- **Description**: Retrieve all system accounts
- **Response**: Array of SystemAccountDTO objects

#### Get System Account by ID

- **GET** `/api/systemaccounts/{id}`
- **Description**: Retrieve a specific system account by ID
- **Parameters**: `id` (short) - Account ID
- **Response**: SystemAccountDTO object

#### Create System Account

- **POST** `/api/systemaccounts`
- **Description**: Create a new system account
- **Request Body**: CreateSystemAccountDTO
- **Response**: Created SystemAccountDTO object

#### Update System Account

- **PUT** `/api/systemaccounts/{id}`
- **Description**: Update an existing system account
- **Parameters**: `id` (short) - Account ID
- **Request Body**: UpdateSystemAccountDTO
- **Response**: No content (204)

#### Delete System Account

- **DELETE** `/api/systemaccounts/{id}`
- **Description**: Delete a system account
- **Parameters**: `id` (short) - Account ID
- **Response**: No content (204)

#### Search System Accounts

- **GET** `/api/systemaccounts/search?keyword={keyword}`
- **Description**: Search system accounts
- **Parameters**: `keyword` (string) - Search term
- **Response**: Array of SystemAccountDTO objects

#### Login

- **POST** `/api/systemaccounts/login`
- **Description**: Login with email and password
- **Request Body**: LoginDTO
- **Response**: LoginResponseDTO object

#### Authenticate

- **POST** `/api/systemaccounts/authenticate`
- **Description**: Authenticate system account
- **Request Body**: LoginDTO
- **Response**: LoginResponseDTO object

## Data Transfer Objects (DTOs)

### CategoryDTO

```json
{
  "categoryId": 1,
  "categoryName": "Technology",
  "categoryDesciption": "Technology news and updates",
  "parentCategoryId": null,
  "isActive": true,
  "parentCategoryName": null,
  "children": []
}
```

### NewsArticleDTO

```json
{
  "newsArticleId": "NEWS001",
  "newsTitle": "Breaking News Title",
  "headline": "Short headline",
  "createdDate": "2024-01-01T10:00:00Z",
  "newsContent": "Full news content...",
  "newsSource": "News Source",
  "categoryId": 1,
  "newsStatus": true,
  "createdById": 1,
  "updatedById": null,
  "modifiedDate": null,
  "categoryName": "Technology",
  "createdByName": "John Doe",
  "tags": [
    {
      "tagId": 1,
      "tagName": "AI",
      "note": "Artificial Intelligence"
    }
  ]
}
```

### TagDTO

```json
{
  "tagId": 1,
  "tagName": "Technology",
  "note": "Technology related content"
}
```

### SystemAccountDTO

```json
{
  "accountId": 1,
  "accountName": "John Doe",
  "accountEmail": "john.doe@example.com",
  "accountRole": 1,
  "roleName": "User"
}
```

## Error Responses

### 400 Bad Request

```json
{
  "message": "Validation failed",
  "errors": {
    "fieldName": ["Error message"]
  }
}
```

### 404 Not Found

```json
{
  "message": "Resource not found"
}
```

### 409 Conflict

```json
{
  "message": "Resource already exists"
}
```

### 500 Internal Server Error

```json
{
  "message": "Internal server error",
  "error": "Detailed error message"
}
```

## Example Usage

### Create a Category

```bash
curl -X POST "https://localhost:7000/api/categories" \
  -H "Content-Type: application/json" \
  -d '{
    "categoryName": "Technology",
    "categoryDesciption": "Technology news and updates",
    "isActive": true
  }'
```

### Create a News Article

```bash
curl -X POST "https://localhost:7000/api/newsarticles" \
  -H "Content-Type: application/json" \
  -d '{
    "newsArticleId": "NEWS001",
    "newsTitle": "AI Breakthrough",
    "headline": "Major AI advancement announced",
    "newsContent": "Detailed content about the AI breakthrough...",
    "newsSource": "Tech News",
    "categoryId": 1,
    "newsStatus": true,
    "createdById": 1,
    "tagIds": [1, 2]
  }'
```

### Login

```bash
curl -X POST "https://localhost:7000/api/systemaccounts/login" \
  -H "Content-Type: application/json" \
  -d '{
    "email": "admin@example.com",
    "password": "password123"
  }'
```

## Swagger Documentation

The API includes Swagger documentation available at:

- Development: `https://localhost:7000/swagger`
- Production: `https://your-domain.com/swagger`

## Notes

- All timestamps are in UTC format
- Password hashing should be implemented in production
- JWT token authentication should be implemented for production use
- CORS is configured to allow all origins (restrict in production)
- The API uses Entity Framework Core with SQL Server
