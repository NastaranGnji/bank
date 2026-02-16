using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using SimpleBank.DataLayer.Context;
using SimpleBank.DataLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleBank.Service.Services.Interface
{
    public interface ITransferService
    {
        public List<Transfer> GetAll();
        public Transfer GetById(long id);
        public Transfer CreateTransfer(long fromAccountId, long toAccountId, long amount);
        public Transfer UpdateTransfer(long transferId, long newAmount);
        public void CancelTransfer(long transferId);

    }
    public class TransferService : ITransferService
    {
        private SimpleBankContext _context;

        public TransferService(SimpleBankContext context)
        {
            _context = context;
        }
      
        public Transfer CreateTransfer(long fromAccountId, long toAccountId, long amount)
        {
            if (fromAccountId == toAccountId)
                throw new InvalidOperationException("حساب مبدا و مقصد نباید یکسان باشند.");

            var from = _context.Accounts.Find(fromAccountId);
            var to = _context.Accounts.Find(toAccountId);

            if (from == null || to == null)
                throw new KeyNotFoundException("حساب پیدا نشد.");

            if (from.Balance < amount)
                throw new InvalidOperationException("موجودی کافی نیست.");

            // بروزرسانی موجودی
            from.Balance -= amount;
            to.Balance += amount;

            var transfer = new Transfer
            {
                FromAccountId = fromAccountId,
                ToAccountId = toAccountId,
                Amount = amount,
                CreatedAt = DateTime.Now,
                IsDelete = false
            };

            _context.Transfers.Add(transfer);


            #region Entry
            // ایجاد Entry ها
            _context.Entries.Add(new Entry
            {
                AccountId = fromAccountId,
                Amount = -amount,
                CreatedAt = DateTime.Now,
                IsDelete = false
            });
            _context.Entries.Add(new Entry
            {
                AccountId = toAccountId,
                Amount = amount,
                IsDelete = false,
                CreatedAt = DateTime.Now
            });
            #endregion
            _context.SaveChanges();

            return transfer;
        }

        public List<Transfer> GetAll() => _context.Transfers.Include(t => t.FromAccount).Include(t => t.ToAccount).ToList();


        public Transfer UpdateTransfer(long transferId, long newAmount)
        {
            var transfer = _context.Transfers.Find(transferId);
            if (transfer == null || transfer.IsDelete)
                throw new KeyNotFoundException("تراکنش پیدا نشد");

            var from = _context.Accounts.Find(transfer.FromAccountId);
            var to = _context.Accounts.Find(transfer.ToAccountId);

            // Undo تراکنش قبلی
            from.Balance += transfer.Amount;
            to.Balance -= transfer.Amount;

            // Remove old entries
            var oldEntries = _context.Entries
                .Where(e => e.AccountId == from.Id || e.AccountId == to.Id)
                .Where(e =>  e.CreatedAt == transfer.CreatedAt)
                .ToList();
            _context.Entries.RemoveRange(oldEntries);

            // Apply new amount
            if (from.Balance < newAmount)
                throw new InvalidOperationException("موجودی کافی نیست");

            from.Balance -= newAmount;
            to.Balance += newAmount;
            transfer.Amount = newAmount;
            transfer.CreatedAt = DateTime.Now;

            // ایجاد Entry جدید
            _context.Entries.Add(new Entry
            {
                AccountId = from.Id,
                Amount = -newAmount,
                CreatedAt = transfer.CreatedAt
            });
            _context.Entries.Add(new Entry
            {
                AccountId = to.Id,
                Amount = newAmount,
                CreatedAt = transfer.CreatedAt
            });

            _context.SaveChanges();
            return transfer;
        }
        public void CancelTransfer(long transferId)
        {
            var transfer = _context.Transfers.Find(transferId);
            if (transfer == null || transfer.IsDelete)
                throw new KeyNotFoundException("تراکنش پیدا نشد");

            var from = _context.Accounts.Find(transfer.FromAccountId);
            var to = _context.Accounts.Find(transfer.ToAccountId);

            // Undo Balance
            from.Balance += transfer.Amount;
            to.Balance -= transfer.Amount;

            // Soft delete
            transfer.IsDelete = true;

            // Optional: Entry Reversal
            _context.Entries.Add(new Entry
            {
                AccountId = from.Id,
                Amount = transfer.Amount,
                CreatedAt = DateTime.Now
            });
            _context.Entries.Add(new Entry
            {
                AccountId = to.Id,
                Amount = -transfer.Amount,
                CreatedAt = DateTime.Now
            });

            _context.SaveChanges();
        }

        public Transfer GetById(long id) => _context.Transfers.FirstOrDefault(t => t.Id == id );

    }
}
