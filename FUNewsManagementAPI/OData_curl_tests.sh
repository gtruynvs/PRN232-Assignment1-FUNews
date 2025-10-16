# OData Testing with curl commands

# 1. Get all news articles
curl -X GET "https://localhost:7000/odata/NewsArticles" \
  -H "Accept: application/json"

# 2. Get news articles with filtering (only active)
curl -X GET "https://localhost:7000/odata/NewsArticles?\$filter=NewsStatus eq true" \
  -H "Accept: application/json"

# 3. Get news articles with ordering
curl -X GET "https://localhost:7000/odata/NewsArticles?\$orderby=CreatedDate desc" \
  -H "Accept: application/json"

# 4. Get news articles with paging
curl -X GET "https://localhost:7000/odata/NewsArticles?\$top=5" \
  -H "Accept: application/json"

# 5. Get news articles with field selection
curl -X GET "https://localhost:7000/odata/NewsArticles?\$select=NewsArticleId,NewsTitle,CreatedDate" \
  -H "Accept: application/json"

# 6. Get news articles with expansion
curl -X GET "https://localhost:7000/odata/NewsArticles?\$expand=Category,Tags,CreatedBy" \
  -H "Accept: application/json"

# 7. Complex query: Active articles with expansion, ordering, and paging
curl -X GET "https://localhost:7000/odata/NewsArticles?\$filter=NewsStatus eq true&\$expand=Category,Tags&\$orderby=CreatedDate desc&\$top=10" \
  -H "Accept: application/json"

# 8. Get count of news articles
curl -X GET "https://localhost:7000/odata/NewsArticles/\$count" \
  -H "Accept: application/json"

# 9. Get count with filtering
curl -X GET "https://localhost:7000/odata/NewsArticles/\$count?\$filter=NewsStatus eq true" \
  -H "Accept: application/json"

# 10. Get all categories
curl -X GET "https://localhost:7000/odata/Categories" \
  -H "Accept: application/json"

# 11. Get all tags
curl -X GET "https://localhost:7000/odata/Tags" \
  -H "Accept: application/json"

# 12. Get system accounts
curl -X GET "https://localhost:7000/odata/SystemAccounts" \
  -H "Accept: application/json"
