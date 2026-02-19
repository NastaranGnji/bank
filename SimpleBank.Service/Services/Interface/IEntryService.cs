using Microsoft.EntityFrameworkCore;
using SimpleBank.DataLayer.Context;
using SimpleBank.DataLayer.Entities;
using SimpleBank.Service.Enums;
using SimpleBank.Service.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleBank.Service.Services.Interface
{
    public interface IEntryService
    {
        public ActionResultDtoViewModel CreateEntryByType(long accountId, long amount , EntryTypeEnum Type);
    
    }
    public class EntryService : IEntryService
    {
        private readonly IRepository<Account> _accountRepository;
        private readonly IRepository<Entry> _entryRepository;

        public EntryService(IRepository<Account> accountRepository, IRepository<Entry> entryRepository)
        {
            _accountRepository = accountRepository;
            _entryRepository = entryRepository;
        }
        public ActionResultDtoViewModel CreateEntryByType(long accountId, long amount, EntryTypeEnum Type)
        {
            if (amount <= 0)
                return new ActionResultDtoViewModel() { IsSuccess = false, Message = "مقدار وارد شده باید بزرگتر از صفر باشد" };

            var account = _accountRepository.Entities.FirstOrDefault(a => a.Id == accountId && !a.IsDelete);
            if (account == null)
                return new ActionResultDtoViewModel() { IsSuccess = false, Message = "حساب پیدا نشد" };

            long entryAmount;

            switch (Type)
            {
                case EntryTypeEnum.Deposit:
                    account.Balance += amount;
                    entryAmount = amount;
                    break;

                case EntryTypeEnum.Withdraw:
                    if (account.Balance < amount)
                        return new ActionResultDtoViewModel() { IsSuccess = false, Message = "موجودی کافی نیست" };

                    account.Balance -= amount;
                    entryAmount = -amount; 
                    break;

                default:
                    return new ActionResultDtoViewModel() { IsSuccess = false, Message = "نوع برداشت یا واریز را انتخاب کنید" };
            }

            var entry = new Entry
            {
                AccountId = account.Id,
                Amount = entryAmount,
                CreatedAt = DateTime.Now,
                Account = account
            };

            _entryRepository.Add(entry);
            _accountRepository.Update(account);
            _accountRepository.SaveChanges();
            _entryRepository.SaveChanges();

            return new ActionResultDtoViewModel() { IsSuccess = true, Message = "عملیات با موفقیت انجام شد" };
        }

    }


}
