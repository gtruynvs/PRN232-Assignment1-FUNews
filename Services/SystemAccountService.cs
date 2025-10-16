using BusinessObjects;
using Microsoft.Extensions.Configuration;
using Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class SystemAccountService : ISystemAccountService
    {
        private readonly ISystemAccountRepository _repo;
        private readonly IConfiguration _configuration;


        public SystemAccountService(ISystemAccountRepository repo, IConfiguration configuration)
        {
            _repo = repo;
            _configuration = configuration;
        }

        public void Add(SystemAccount account) => _repo.Add(account);
        public void Delete(short id) => _repo.Delete(id);
        public List<SystemAccount> GetAll() => _repo.GetAll();
        public SystemAccount? GetByEmail(string email) => _repo.GetByEmail(email);
        public SystemAccount? GetById(short id) => _repo.GetById(id);
        public SystemAccount? Login(string email, string password) => _repo.Login(email, password);
        public List<SystemAccount> Search(string keyword) => _repo.Search(keyword);
        public void Update(SystemAccount account) => _repo.Update(account);
        public SystemAccount Authenticate(string email, string password)
        {
            // Đọc từ appsettings.json
            var adminEmail = _configuration["AdminAccount:Email"];
            var adminPassword = _configuration["AdminAccount:Password"];

            if (email == adminEmail && password == adminPassword)
            {
                return new SystemAccount
                {
                    AccountId = -1,
                    AccountEmail = adminEmail,
                    AccountPassword = adminPassword,
                    AccountName = "Super Admin",
                    AccountRole = 0
                };
            }

            return _repo.GetAll()
                        .FirstOrDefault(a => a.AccountEmail == email && a.AccountPassword == password);
        }
    }
}
