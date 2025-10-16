using BusinessObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public interface ISystemAccountService
    {
        List<SystemAccount> GetAll();
        SystemAccount? GetById(short id);
        SystemAccount? GetByEmail(string email);
        void Add(SystemAccount account);
        void Update(SystemAccount account);
        void Delete(short id);
        List<SystemAccount> Search(string keyword);
        SystemAccount? Login(string email, string password);
        SystemAccount Authenticate(string email, string password);
    }
}
