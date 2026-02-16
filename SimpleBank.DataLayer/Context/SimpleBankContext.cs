using Microsoft.EntityFrameworkCore;
using SimpleBank.DataLayer.Entities;
using SimpleBank.DataLayer.Entities.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleBank.DataLayer.Context
{
    public class SimpleBankContext : DbContext
    {

        public SimpleBankContext(DbContextOptions<SimpleBankContext> options) : base(options)
        {

        }

        #region User
        public DbSet<User> Users { get; set; }

        #endregion
        #region Account
        public DbSet<Account> Accounts { get; set; }

        #endregion
        #region Entry
        public DbSet<Entry> Entries { get; set; }

        #endregion
        #region Transfer
        public DbSet<Transfer> Transfers { get; set; }

        #endregion
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            var cascadeFKs = modelBuilder.Model.GetEntityTypes()
              .SelectMany(t => t.GetForeignKeys())
              .Where(fk => !fk.IsOwnership && fk.DeleteBehavior == DeleteBehavior.Cascade);

            foreach (var fk in cascadeFKs)
                fk.DeleteBehavior = DeleteBehavior.Restrict;
            //برای اینکه اونایی ک ایزدیلیتشون فالس نیستو برگردونه
            modelBuilder.Entity<User>().HasQueryFilter(u => !u.IsDelete);
            //یونیک کردن یوزرنیم
            //بدون فیلتر
            //modelBuilder.Entity<User>()
            //    .HasIndex(u => u.UserName)
            //    .IsUnique();


            //یونیک کردن یوزرنیم
            //با فیلتر
            modelBuilder.Entity<User>().HasIndex(u => u.UserName).IsUnique().HasFilter("[IsDelete] != 1");
            modelBuilder.Entity<Account>().HasQueryFilter(u => !u.IsDelete);
            modelBuilder.Entity<Entry>().HasQueryFilter(u => !u.IsDelete);
            modelBuilder.Entity<Transfer>().HasQueryFilter(u => !u.IsDelete);
            #region Relation

            // User → Account
            modelBuilder.Entity<Account>()
                .HasOne(a => a.Owner)
                .WithMany(u => u.Accounts)
                .HasForeignKey(a => a.OwnerId);

            // Account → Entries
            modelBuilder.Entity<Entry>()
                .HasOne(e => e.Account)
                .WithMany(a => a.Entries)
                .HasForeignKey(e => e.AccountId);
      
            // User → Account
            modelBuilder.Entity<Account>()
                .HasOne(a => a.Owner)
                .WithMany(u => u.Accounts)
                .HasForeignKey(a => a.OwnerId);

            // Account → Entries
            modelBuilder.Entity<Entry>()
                .HasOne(e => e.Account)
                .WithMany(a => a.Entries)
                .HasForeignKey(e => e.AccountId);

            // Account → Transfers (FromAccount)
            modelBuilder.Entity<Transfer>()
                .HasOne(t => t.FromAccount)
                .WithMany(a => a.TransfersFrom)
                .HasForeignKey(t => t.FromAccountId)
                .OnDelete(DeleteBehavior.Restrict); // مهم برای جلوگیری از cascade loop

            // Account → Transfers (ToAccount)
            modelBuilder.Entity<Transfer>()
                .HasOne(t => t.ToAccount)
                .WithMany(a => a.TransfersTo)
                .HasForeignKey(t => t.ToAccountId)
                .OnDelete(DeleteBehavior.Restrict); // جلوگیری از cascade loop
            #endregion
        }

    }
}
