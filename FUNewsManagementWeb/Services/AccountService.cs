using FUNewsManagementWeb.Models;
using Newtonsoft.Json;
using System.Text;

namespace FUNewsManagementWeb.Services
{
    public class AccountService
    {
        private readonly ApiService _apiService;

        public AccountService(ApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<List<SystemAccountViewModel>?> GetAllAccountsAsync()
        {
            return await _apiService.GetListAsync<SystemAccountViewModel>("/api/systemaccounts");
        }

        public async Task<SystemAccountViewModel?> GetAccountByIdAsync(short id)
        {
            return await _apiService.GetAsync<SystemAccountViewModel>($"/api/systemaccounts/{id}");
        }

        public async Task<bool> CreateAccountAsync(CreateSystemAccountViewModel account)
        {
            var result = await _apiService.PostAsync<object>("/api/systemaccounts", account);
            return result != null;
        }

        public async Task<bool> UpdateAccountAsync(short id, UpdateSystemAccountViewModel account)
        {
            return await _apiService.PutAsync($"/api/systemaccounts/{id}", account);
        }

        public async Task<bool> DeleteAccountAsync(short id)
        {
            return await _apiService.DeleteAsync($"/api/systemaccounts/{id}");
        }

        public async Task<List<SystemAccountViewModel>?> SearchAccountsAsync(string keyword)
        {
            return await _apiService.GetListAsync<SystemAccountViewModel>($"/api/systemaccounts/search?keyword={Uri.EscapeDataString(keyword)}");
        }

        public async Task<LoginResponse?> LoginAsync(LoginViewModel login)
        {
            var loginData = new
            {
                email = login.Email,
                password = login.Password
            };

            return await _apiService.PostAsync<LoginResponse>("/api/systemaccounts/login", loginData);
        }

        public async Task<LoginResponse?> AuthenticateAsync(LoginViewModel login)
        {
            var loginData = new
            {
                email = login.Email,
                password = login.Password
            };

            return await _apiService.PostAsync<LoginResponse>("/api/systemaccounts/authenticate", loginData);
        }
    }

    public class LoginResponse
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public SystemAccountViewModel? Account { get; set; }
        public string? Token { get; set; }
    }
}
