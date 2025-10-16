using BusinessObjects;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessObjects
{
    public class SystemAccountDAO
    {
        private readonly FunewsManagementContext _context;

        public SystemAccountDAO(FunewsManagementContext context)
        {
            _context = context;
        }

        public List<SystemAccount> GetAllAccounts()
        {
            return _context.SystemAccounts
                .Include(a => a.NewsArticles)
                .ToList();
        }

        public SystemAccount? GetAccountById(short id)
        {
            return _context.SystemAccounts
                .Include(a => a.NewsArticles)
                .FirstOrDefault(a => a.AccountId == id);
        }

        public SystemAccount? GetAccountByEmail(string email)
        {
            return _context.SystemAccounts
                .FirstOrDefault(a => a.AccountEmail != null && a.AccountEmail.ToLower() == email.ToLower());
        }

        public void AddAccount(SystemAccount account)
        {
            _context.SystemAccounts.Add(account);
            _context.SaveChanges();
        }

        public void UpdateAccount(SystemAccount account)
        {
            _context.SystemAccounts.Update(account);
            _context.SaveChanges();
        }

        public void DeleteAccount(short id)
        {
            var account = _context.SystemAccounts
                .Include(a => a.NewsArticles)
                .FirstOrDefault(a => a.AccountId == id);

            if (account == null)
                throw new Exception("Account not found.");

            if (account.NewsArticles != null && account.NewsArticles.Any())
                throw new Exception("Cannot delete this account because it is associated with existing news articles.");

            _context.SystemAccounts.Remove(account);
            _context.SaveChanges();
        }

        public List<SystemAccount> SearchAccounts(string keyword)
        {
            return _context.SystemAccounts
                .Where(a => (a.AccountName != null && a.AccountName.Contains(keyword)) ||
                            (a.AccountEmail != null && a.AccountEmail.Contains(keyword)))
                .ToList();
        }

        public SystemAccount? Login(string email, string password)
        {
            return _context.SystemAccounts
                .FirstOrDefault(a =>
                    a.AccountEmail != null &&
                    a.AccountPassword != null &&
                    a.AccountEmail.ToLower() == email.ToLower() &&
                    a.AccountPassword == password);
        }
    }
}
