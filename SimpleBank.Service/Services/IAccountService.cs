using Microsoft.EntityFrameworkCore;
using SimpleBank.DataLayer.Context;
using SimpleBank.DataLayer.Entities;
using SimpleBank.Service.Services.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleBank.Service.Services
{
    public interface IAccountService
    {
        public List<Account> GetAll();
        public Account? GetById(long id);
        public void Add(Account account);
        void Update(Account account);
        public void Delete(long id);
    }
    public class AccountService : IAccountService
    {
        private SimpleBankContext _context;

        public AccountService(SimpleBankContext context)
        {
            _context = context;
        }

        public List<Account> GetAll() => _context.Accounts.Include(a => a.Owner).ToList();

        public Account? GetById(long id) => _context.Accounts.Include(a => a.Owner).FirstOrDefault(a => a.Id == id);

        public void Add(Account account)
        {
            account.CreatedAt = DateTime.UtcNow;
            _context.Accounts.Add(account);
            _context.SaveChanges();
        }

        public void Update(Account account)
        {
            var dbAccount = _context.Accounts.Find(account.Id);
            if (dbAccount == null) throw new Exception("Account not found");

            dbAccount.CardNumber = account.CardNumber;
            dbAccount.Balance = account.Balance;
            dbAccount.Currency = account.Currency;
            dbAccount.IsDelete = account.IsDelete;
            _context.SaveChanges();
        }
        public void Delete(long id)
        {
            var dbAccount = _context.Accounts.Find(id);
            if (dbAccount == null) throw new Exception("Account not found");
            dbAccount.IsDelete = true;
            Update(dbAccount);
        }
    }
}
