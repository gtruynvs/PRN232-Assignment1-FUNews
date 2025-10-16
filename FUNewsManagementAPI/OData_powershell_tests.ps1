# OData Testing with PowerShell commands

# 1. Get all news articles
Invoke-RestMethod -Uri "https://localhost:7000/odata/NewsArticles" -Method Get -ContentType "application/json"

# 2. Get news articles with filtering (only active)
Invoke-RestMethod -Uri "https://localhost:7000/odata/NewsArticles?`$filter=NewsStatus eq true" -Method Get -ContentType "application/json"

# 3. Get news articles with ordering
Invoke-RestMethod -Uri "https://localhost:7000/odata/NewsArticles?`$orderby=CreatedDate desc" -Method Get -ContentType "application/json"

# 4. Get news articles with paging
Invoke-RestMethod -Uri "https://localhost:7000/odata/NewsArticles?`$top=5" -Method Get -ContentType "application/json"

# 5. Get news articles with field selection
Invoke-RestMethod -Uri "https://localhost:7000/odata/NewsArticles?`$select=NewsArticleId,NewsTitle,CreatedDate" -Method Get -ContentType "application/json"

# 6. Get news articles with expansion
Invoke-RestMethod -Uri "https://localhost:7000/odata/NewsArticles?`$expand=Category,Tags,CreatedBy" -Method Get -ContentType "application/json"

# 7. Complex query: Active articles with expansion, ordering, and paging
Invoke-RestMethod -Uri "https://localhost:7000/odata/NewsArticles?`$filter=NewsStatus eq true&`$expand=Category,Tags&`$orderby=CreatedDate desc&`$top=10" -Method Get -ContentType "application/json"

# 8. Get count of news articles
Invoke-RestMethod -Uri "https://localhost:7000/odata/NewsArticles/`$count" -Method Get -ContentType "application/json"

# 9. Get count with filtering
Invoke-RestMethod -Uri "https://localhost:7000/odata/NewsArticles/`$count?`$filter=NewsStatus eq true" -Method Get -ContentType "application/json"

# 10. Get all categories
Invoke-RestMethod -Uri "https://localhost:7000/odata/Categories" -Method Get -ContentType "application/json"

# 11. Get all tags
Invoke-RestMethod -Uri "https://localhost:7000/odata/Tags" -Method Get -ContentType "application/json"

# 12. Get system accounts
Invoke-RestMethod -Uri "https://localhost:7000/odata/SystemAccounts" -Method Get -ContentType "application/json"
