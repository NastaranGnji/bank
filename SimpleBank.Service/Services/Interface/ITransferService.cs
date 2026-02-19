using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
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
    public interface ITransferService
    {

        ActionResultDtoViewModel CreateTransfer(string toCardNumber, long fromAccountId, long amount);

        public ReportViewModel GetTransferById(long transferId);
        public void FinalizePendingTransfers();

    }
    public class TransferService : ITransferService
    {

        private readonly IRepository<Account> _accountRepository;
        private readonly IRepository<Transfer> _transferRepository;

        public TransferService(
            IRepository<Account> accountRepository,
            IRepository<Transfer> transferRepository)
        {
            _accountRepository = accountRepository;
            _transferRepository = transferRepository;
        }

    
        public ActionResultDtoViewModel CreateTransfer(string toCardNumber, long fromAccountId, long amount)
        {
            if (amount <= 0)
                return new ActionResultDtoViewModel() { IsSuccess = false, Message = "مبلغ باید بزرگتر از صفر باشد" };

            var fromAccount = _accountRepository.Entities
                .FirstOrDefault(a => a.Id == fromAccountId && !a.IsDelete);

            if (fromAccount == null)
                return new ActionResultDtoViewModel() { IsSuccess = false, Message = "حساب مبدا پیدا نشد" };

            var toAccount = _accountRepository.Entities
                .FirstOrDefault(a => a.CardNumber == toCardNumber && !a.IsDelete);

            if (toAccount == null)
                return new ActionResultDtoViewModel() { IsSuccess = false, Message = "حساب مقصد پیدا نشد" };

            if (toAccount.Id == fromAccount.Id)
                return new ActionResultDtoViewModel() { IsSuccess = false, Message = "حساب مبدا و مقصد نمیتواند مشابه باشد" };

            var pendingAmount = _transferRepository.Entities
                .Where(t => t.FromAccountId == fromAccountId && !t.IsDelete  &&
                            t.Status == (int)TransferStatusEnum.InitialApproval)
                .Sum(t => (long?)t.Amount) ?? 0;

            var availableBalance = fromAccount.Balance - pendingAmount;

            if (availableBalance < amount)
                return new ActionResultDtoViewModel() { IsSuccess = false, Message = "موجودی کافی نیست" }; 

            var transfer = new Transfer
            {
                FromAccountId = fromAccount.Id,
                ToAccountId = toAccount.Id,
                Amount = amount,
                Status = (int)TransferStatusEnum.InitialApproval,
                CreatedAt = DateTime.Now,
                IsDelete=false,
                ModifiedDate= DateTime.Now,
            };

            _transferRepository.Add(transfer);
            _transferRepository.SaveChanges();

            return new ActionResultDtoViewModel() { IsSuccess = true, Message = "انتقال ثبت شد و در انتظار تایید نهایی است" }; ;
        }
        public ReportViewModel GetTransferById(long transferId)
        {
            var transfer = _transferRepository.Entities
                .FirstOrDefault(t => t.Id == transferId && !t.IsDelete);

            if (transfer == null)
                return null;

            return new ReportViewModel
            {
                Id = transfer.Id,
                Amount = transfer.Amount,
                TransactionType = transfer.Status == (int)TransferStatusEnum.FinalApproval ? "برداشت" : "بلوکه شده",
                CardNumber = transfer.FromAccount?.CardNumber ?? transfer.FromAccountId.ToString(),
                RelatedCardNumber = transfer.ToAccount?.CardNumber ?? transfer.ToAccountId.ToString(),
                CurrentBalance = transfer.FromAccount?.Balance ?? 0
            };
        }
        public void FinalizePendingTransfers()
        {
            var now = DateTime.Now;
            bool anyUpdated = false;

            var pendingTransfers = _transferRepository.Entities
               .Where(t => !t.IsDelete &&
                           t.Status == (int)TransferStatusEnum.InitialApproval &&
                           t.CreatedAt >= now.AddHours(-6) &&
                           t.CreatedAt <= now)
               .ToList();

            foreach (var transfer in pendingTransfers)
            {
                var fromAccount = _accountRepository.Entities
                    .FirstOrDefault(a => a.Id == transfer.FromAccountId && !a.IsDelete);

                var toAccount = _accountRepository.Entities
                    .FirstOrDefault(a => a.Id == transfer.ToAccountId && !a.IsDelete);

                if (fromAccount == null || toAccount == null)
                    continue;

                if (fromAccount.Balance < transfer.Amount)
                    continue;

                fromAccount.Balance -= transfer.Amount;
                fromAccount.ModifiedDate = DateTime.Now;
                toAccount.Balance += transfer.Amount;
                toAccount.ModifiedDate = DateTime.Now;

                transfer.Status = (int)TransferStatusEnum.FinalApproval;
                transfer.ModifiedDate = DateTime.Now;

                _accountRepository.Update(fromAccount);
                _accountRepository.Update(toAccount);
                _transferRepository.Update(transfer);

                anyUpdated = true; 
            }

            if (anyUpdated)
            {
                _accountRepository.SaveChanges();
                _transferRepository.SaveChanges();
            }
        }


    }
}
