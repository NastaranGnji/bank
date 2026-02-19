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
    public interface IReportService
    {
        public List<ReportViewModel> GetAccountTransactions(long accountId, DateTime? from = null, DateTime? to = null);
    }
    public class ReportService : IReportService
    {
        private readonly IRepository<Account> _accountRepository;
        private readonly IRepository<Entry> _entryRepository;
        private readonly IRepository<Transfer> _transferRepository;

        public ReportService( IRepository<Account> accountRepository,IRepository<Entry> entryRepository, IRepository<Transfer> transferRepository)
        {
            _accountRepository = accountRepository;
            _entryRepository = entryRepository;
            _transferRepository = transferRepository;
        }


        public List<ReportViewModel> GetAccountTransactions( long accountId, DateTime? from = null,DateTime? to = null)
        {
            var account = _accountRepository.Entities.FirstOrDefault(a => a.Id == accountId && !a.IsDelete);

            if (account == null)return new List<ReportViewModel>();

         //برداشت
            var entryQuery = _entryRepository.Entities.Where(e => e.AccountId == accountId && !e.IsDelete);

      //انتقال
            var transferQueryOut = _transferRepository.Entities.Where(t => t.FromAccountId == accountId && !t.IsDelete);

            var transferQueryIn = _transferRepository.Entities.Where(t => t.ToAccountId == accountId);

      
            if (from.HasValue)
            {
                entryQuery = entryQuery.Where(e => e.CreatedAt.Date >= from.Value);
                transferQueryOut = transferQueryOut.Where(t => t.CreatedAt >= from.Value);
                transferQueryIn = transferQueryIn.Where(t => t.CreatedAt >= from.Value);
            }
            if (to.HasValue)
            {
                entryQuery = entryQuery.Where(e => e.CreatedAt.Date <= to.Value);
                transferQueryOut = transferQueryOut.Where(t => t.CreatedAt <= to.Value);
                transferQueryIn = transferQueryIn.Where(t => t.CreatedAt <= to.Value);
            }

            var report = new List<ReportViewModel>();

       
            report.AddRange(entryQuery.Select(e => new ReportViewModel
            {
                CardNumber = account.CardNumber,
                CurrentBalance = account.Balance,
                TransactionDate = e.CreatedAt,
                TransactionType = e.Amount >= 0 ? "واریز" : "برداشت",
                Amount = e.Amount,
                RelatedCardNumber = null
            }));

            
            report.AddRange(transferQueryOut.Select(t => new ReportViewModel
            {
                CardNumber = account.CardNumber,
                CurrentBalance = account.Balance,
                TransactionDate = t.CreatedAt,
                TransactionType = t.Status == (int)TransferStatusEnum.FinalApproval ? "برداشت" : "بلوکه شده",
                Amount = t.Amount,
                RelatedCardNumber = t.ToAccount.CardNumber
            }));

        
            report.AddRange(transferQueryIn.Select(t => new ReportViewModel
            {
                CardNumber = account.CardNumber,
                CurrentBalance = account.Balance,
                TransactionDate = t.CreatedAt,
                TransactionType = t.Status == (int)TransferStatusEnum.FinalApproval ? "واریز" : "بلوکه شده",
                Amount = t.Amount,
                RelatedCardNumber = t.FromAccount.CardNumber
            }));

      
            return report.OrderBy(r => r.TransactionDate).ToList();
        }
    

}
}
