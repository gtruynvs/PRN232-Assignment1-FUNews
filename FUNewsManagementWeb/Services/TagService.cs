using FUNewsManagementWeb.Models;

namespace FUNewsManagementWeb.Services
{
    public class TagService
    {
        private readonly ApiService _apiService;

        public TagService(ApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<List<TagViewModel>?> GetAllTagsAsync()
        {
            return await _apiService.GetListAsync<TagViewModel>("/api/tags");
        }

        public async Task<TagViewModel?> GetTagByIdAsync(int id)
        {
            return await _apiService.GetAsync<TagViewModel>($"/api/tags/{id}");
        }

        public async Task<bool> CreateTagAsync(CreateTagViewModel tag)
        {
            var result = await _apiService.PostAsync<object>("/api/tags", tag);
            return result != null;
        }

        public async Task<bool> UpdateTagAsync(int id, UpdateTagViewModel tag)
        {
            return await _apiService.PutAsync($"/api/tags/{id}", tag);
        }

        public async Task<bool> DeleteTagAsync(int id)
        {
            return await _apiService.DeleteAsync($"/api/tags/{id}");
        }

        public async Task<List<TagViewModel>?> SearchTagsAsync(string keyword)
        {
            return await _apiService.GetListAsync<TagViewModel>($"/api/tags/search?keyword={Uri.EscapeDataString(keyword)}");
        }
    }
}
