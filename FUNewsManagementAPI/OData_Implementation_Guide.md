# OData Implementation for FU News Management API

This document describes the OData implementation added to the FU News Management System.

## Overview

OData (Open Data Protocol) has been integrated into the API to provide advanced querying capabilities including filtering, sorting, paging, and expansion of related entities.

## Configuration

### 1. NuGet Package Added
- `Microsoft.AspNetCore.OData` version 8.0.11

### 2. Program.cs Configuration
- Added OData services with query options: Select, Filter, OrderBy, Expand, Count
- Set maximum top limit to 100 records
- Configured entity sets for all business objects
- Added OData route components with `/odata` prefix

### 3. Entity Sets Configured
- **NewsArticles**: News articles with Category, CreatedBy, and Tags relationships
- **Categories**: Categories with ParentCategory and NewsArticles relationships  
- **Tags**: Tags with NewsArticles relationships
- **SystemAccounts**: System accounts with CreatedNewsArticles and UpdatedNewsArticles relationships

## OData Endpoints

### Main OData Controller
The `ODataController` provides standard OData endpoints:

- `GET /odata/NewsArticles` - Query news articles
- `GET /odata/Categories` - Query categories
- `GET /odata/Tags` - Query tags
- `GET /odata/SystemAccounts` - Query system accounts

### Individual Controller OData Endpoints
Each controller also has OData-specific endpoints:

- `GET /api/NewsArticles/odata` - OData query for news articles
- `GET /api/NewsArticles/odata({key})` - Get single news article by key
- `GET /api/Categories/odata` - OData query for categories
- `GET /api/Categories/odata({key})` - Get single category by key
- `GET /api/Tags/odata` - OData query for tags
- `GET /api/Tags/odata({key})` - Get single tag by key
- `GET /api/SystemAccounts/odata` - OData query for system accounts
- `GET /api/SystemAccounts/odata({key})` - Get single system account by key

## Query Capabilities

### Supported OData Query Options

1. **$filter** - Filter results based on conditions
   ```
   GET /odata/NewsArticles?$filter=NewsStatus eq true
   GET /odata/NewsArticles?$filter=contains(NewsTitle,'news')
   GET /odata/NewsArticles?$filter=CreatedDate ge 2024-01-01T00:00:00Z
   ```

2. **$orderby** - Sort results
   ```
   GET /odata/NewsArticles?$orderby=CreatedDate desc
   GET /odata/NewsArticles?$orderby=NewsTitle asc, CreatedDate desc
   ```

3. **$top** - Limit number of results (max 100)
   ```
   GET /odata/NewsArticles?$top=10
   ```

4. **$skip** - Skip number of results for paging
   ```
   GET /odata/NewsArticles?$skip=20&$top=10
   ```

5. **$select** - Choose specific fields
   ```
   GET /odata/NewsArticles?$select=NewsArticleId,NewsTitle,CreatedDate
   ```

6. **$expand** - Include related entities (max depth 3)
   ```
   GET /odata/NewsArticles?$expand=Category,Tags,CreatedBy
   ```

7. **$count** - Get count of results
   ```
   GET /odata/NewsArticles/$count
   GET /odata/NewsArticles/$count?$filter=NewsStatus eq true
   ```

### Complex Query Examples

1. **Active news articles with related data, ordered by date, top 10:**
   ```
   GET /odata/NewsArticles?$filter=NewsStatus eq true&$expand=Category,Tags&$orderby=CreatedDate desc&$top=10
   ```

2. **News articles by specific author with category expansion:**
   ```
   GET /odata/NewsArticles?$filter=CreatedById eq 1&$expand=Category
   ```

3. **Categories with their news articles count:**
   ```
   GET /odata/Categories?$expand=NewsArticles&$select=CategoryId,CategoryName
   ```

## Security Considerations

- Maximum expansion depth is limited to 3 levels
- Maximum any/all expression depth is limited to 3 levels
- Top limit is set to 100 records to prevent large data transfers
- All existing authentication and authorization mechanisms remain in place

## Testing

Use the provided `OData_Test_Queries.http` file to test various OData query scenarios. The file contains examples of:

- Basic entity queries
- Filtering operations
- Sorting and paging
- Field selection
- Entity expansion
- Count queries
- Complex combined queries

## Benefits

1. **Flexible Querying**: Clients can request exactly the data they need
2. **Reduced Network Traffic**: Use $select to get only required fields
3. **Efficient Paging**: Built-in $top and $skip for pagination
4. **Rich Filtering**: Complex filtering expressions
5. **Related Data**: Expand related entities in single requests
6. **Standard Protocol**: Follows OData standards for interoperability

## Migration Notes

- Existing REST API endpoints remain unchanged
- OData endpoints are additive and don't break existing functionality
- Both traditional REST and OData endpoints can be used simultaneously
- OData provides enhanced querying capabilities while maintaining backward compatibility
