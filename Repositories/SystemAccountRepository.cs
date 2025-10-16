using BusinessObjects;
using DataAccessObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories
{
    public class SystemAccountRepository : ISystemAccountRepository
    {
        private readonly SystemAccountDAO _dao;

        public SystemAccountRepository(SystemAccountDAO dao)
        {
            _dao = dao;
        }

        public void Add(SystemAccount account) => _dao.AddAccount(account);

        public void Delete(short id) => _dao.DeleteAccount(id);

        public List<SystemAccount> GetAll() => _dao.GetAllAccounts();

        public SystemAccount? GetByEmail(string email) => _dao.GetAccountByEmail(email);

        public SystemAccount? GetById(short id) => _dao.GetAccountById(id);

        public SystemAccount? Login(string email, string password) => _dao.Login(email, password);

        public List<SystemAccount> Search(string keyword) => _dao.SearchAccounts(keyword);

        public void Update(SystemAccount account) => _dao.UpdateAccount(account);
    }
}
