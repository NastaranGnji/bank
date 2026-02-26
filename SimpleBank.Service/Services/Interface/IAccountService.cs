using Microsoft.Identity.Client;
using SimpleBank.DataLayer.Entities;
using SimpleBank.DataLayer.Entities.User;
using SimpleBank.Service.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleBank.Service.Services.Interface
{
    public interface IAccountService
    {
        public ActionResultDtoViewModel ChangeCardNumber(long accountId);
        public long? GetAccountIdByUserId(long userId);
    }
    public class AccountService : IAccountService
    {
        private readonly IRepository<Account> _accountRepository;
        private readonly IUserService _userService;

        public AccountService(IRepository<Account> accountRepository, IUserService userService)
        {
            _accountRepository = accountRepository;
            _userService = userService;
        }

        public ActionResultDtoViewModel ChangeCardNumber(long accountId)
        {
            var account = _accountRepository.Entities.FirstOrDefault(a => a.Id == accountId && !a.IsDelete);
            if (account == null)
                return new ActionResultDtoViewModel() { IsSuccess = false, Message = "حساب کاربری یافت نشد." };

            var newCardNumber = _userService.GenerateCardNumber();


            account.CardNumber = newCardNumber;
            account.ModifiedDate = DateTime.Now;

            _accountRepository.Update(account);
            _accountRepository.SaveChanges();

            return new ActionResultDtoViewModel() { IsSuccess = true, Message = newCardNumber };

        }

        public long? GetAccountIdByUserId(long userId)
        {
            var account = _accountRepository.Entities
                .FirstOrDefault(a => a.OwnerId == userId && !a.IsDelete);

            if (account == null)
                return null;

            return account.Id;
        }


    }




}
