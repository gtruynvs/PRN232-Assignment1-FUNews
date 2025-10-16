using FUNewsManagementWeb.Models;

namespace FUNewsManagementWeb.Services
{
    public class CategoryService
    {
        private readonly ApiService _apiService;

        public CategoryService(ApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<List<CategoryViewModel>?> GetAllCategoriesAsync()
        {
            return await _apiService.GetListAsync<CategoryViewModel>("/api/categories");
        }

        public async Task<CategoryViewModel?> GetCategoryByIdAsync(short id)
        {
            return await _apiService.GetAsync<CategoryViewModel>($"/api/categories/{id}");
        }

        public async Task<bool> CreateCategoryAsync(CreateCategoryViewModel category)
        {
            var result = await _apiService.PostAsync<object>("/api/categories", category);
            return result != null;
        }

        public async Task<bool> UpdateCategoryAsync(short id, UpdateCategoryViewModel category)
        {
            return await _apiService.PutAsync($"/api/categories/{id}", category);
        }

        public async Task<bool> DeleteCategoryAsync(short id)
        {
            return await _apiService.DeleteAsync($"/api/categories/{id}");
        }

        public async Task<List<CategoryViewModel>?> SearchCategoriesAsync(string keyword)
        {
            return await _apiService.GetListAsync<CategoryViewModel>($"/api/categories/search?keyword={Uri.EscapeDataString(keyword)}");
        }

        public async Task<List<CategoryViewModel>?> GetChildCategoriesAsync(short parentId)
        {
            return await _apiService.GetListAsync<CategoryViewModel>($"/api/categories/{parentId}/children");
        }
    }
}
