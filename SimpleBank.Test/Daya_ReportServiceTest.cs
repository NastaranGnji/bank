using Microsoft.EntityFrameworkCore;
using Moq;
using SimpleBank.DataLayer.Entities;
using SimpleBank.Service.Services;
using SimpleBank.Service.Services.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleBank.Test
{
    [TestClass]
    public class Daya_ReportServiceTest
    {
        private Mock<IRepository<Account>> _accountRepositoryMock;
        private Mock<IRepository<Entry>> _entryRepositoryMock;
        private Mock<IRepository<Transfer>> _transferRepositoryMock;
        private ReportService _reportService;
        [TestInitialize]
        public void Setup()
        {
            _transferRepositoryMock = new Mock<IRepository<Transfer>>();
            _accountRepositoryMock = new Mock<IRepository<Account>>();
            _entryRepositoryMock = new Mock<IRepository<Entry>>();

            _reportService = new ReportService(_accountRepositoryMock.Object, _entryRepositoryMock.Object, _transferRepositoryMock.Object);
        }

        #region DbSet
        private Mock<DbSet<Account>> CreateAccountDbSetMock()
        {
            var elements = new List<Account> {
            new Account() { Id = 1, OwnerId = 7, CardNumber = "183075302306", Balance = 300000000, Currency = "IRR", CreatedAt = DateTime.Now.AddDays(-3), IsDelete = false },
            new Account() { Id = 2, OwnerId = 8, CardNumber = "201232367646", Balance = 4500000000, Currency = "IRR", CreatedAt = DateTime.Now, IsDelete = false },
            new Account() { Id = 3, OwnerId = 9, CardNumber = "609818818831", Balance = 4500000000, Currency = "IRR", CreatedAt = DateTime.Now, IsDelete = true },
            new Account() { Id = 4, OwnerId = 12, CardNumber = "609818818831", Balance = 7500000000, Currency = "IRR", CreatedAt = DateTime.Now, IsDelete = false }
    }.AsQueryable();

            var queryable = elements.AsQueryable();
            var dbSetMock = new Mock<DbSet<Account>>();
            dbSetMock.As<IQueryable<Account>>().Setup(m => m.Provider).Returns(queryable.Provider);
            dbSetMock.As<IQueryable<Account>>().Setup(m => m.Expression).Returns(queryable.Expression);
            dbSetMock.As<IQueryable<Account>>().Setup(m => m.ElementType).Returns(queryable.ElementType);
            dbSetMock.As<IQueryable<Account>>().Setup(m => m.GetEnumerator()).Returns(queryable.GetEnumerator());

            return dbSetMock;
        }
        private Mock<DbSet<Transfer>> CreateDbSetMockTransfer()
        {
            var account1 = new Account { Id = 1, CardNumber = "183075302306", Balance = 300000000, IsDelete = false };
            var account2 = new Account { Id = 2, CardNumber = "201232367646", Balance = 4500000000, IsDelete = false };
            var account4 = new Account { Id = 4, CardNumber = "609818818832", Balance = 7500000000, IsDelete = false };

            var elements = new List<Transfer> {
            new Transfer() {  Id = 1, FromAccountId = 1, ToAccountId = 2, Amount = 100000000, Status = 2, CreatedAt = DateTime.Now, IsDelete = false, FromAccount = account1, ToAccount = account2 },
            new Transfer() {  Id = 2, FromAccountId = 2, ToAccountId = 4, Amount = 500000000, Status = 1, CreatedAt = DateTime.Now, IsDelete = false,FromAccount = account2, ToAccount = account4  },
            new Transfer() {  Id = 3, FromAccountId = 1, ToAccountId = 4, Amount = 200000000, Status = 1, CreatedAt = DateTime.Now.AddDays(-3), IsDelete = false, FromAccount = account1, ToAccount = account4 }
              }.AsQueryable();

            var queryable = elements.AsQueryable();
            var dbSetMock = new Mock<DbSet<Transfer>>();
            dbSetMock.As<IQueryable<Transfer>>().Setup(m => m.Provider).Returns(queryable.Provider);
            dbSetMock.As<IQueryable<Transfer>>().Setup(m => m.Expression).Returns(queryable.Expression);
            dbSetMock.As<IQueryable<Transfer>>().Setup(m => m.ElementType).Returns(queryable.ElementType);
            dbSetMock.As<IQueryable<Transfer>>().Setup(m => m.GetEnumerator()).Returns(queryable.GetEnumerator());

            return dbSetMock;
        }
        private Mock<DbSet<Entry>> CreateDbSetMockEntry()
        {
            var elements = new List<Entry> {
             new Entry() { Id = 1, AccountId = 1, Amount = -100000000, CreatedAt = DateTime.Now, IsDelete = false },
    new Entry() { Id = 2, AccountId = 2, Amount = 500000000, CreatedAt = DateTime.Now, IsDelete = false },
    new Entry() { Id = 3, AccountId = 2, Amount = 1000000, CreatedAt = DateTime.Now, IsDelete = false },
    new Entry() { Id = 4, AccountId = 1, Amount = -500000, CreatedAt = DateTime.Now.AddDays(-3), IsDelete = false }
             }.AsQueryable();

            var queryable = elements.AsQueryable();
            var dbSetMock = new Mock<DbSet<Entry>>();
            dbSetMock.As<IQueryable<Entry>>().Setup(m => m.Provider).Returns(queryable.Provider);
            dbSetMock.As<IQueryable<Entry>>().Setup(m => m.Expression).Returns(queryable.Expression);
            dbSetMock.As<IQueryable<Entry>>().Setup(m => m.ElementType).Returns(queryable.ElementType);
            dbSetMock.As<IQueryable<Entry>>().Setup(m => m.GetEnumerator()).Returns(queryable.GetEnumerator());

            return dbSetMock;
        }
        #endregion

        [TestMethod]
        public void GetReportByDate_ValidTest()
        {
            // Arrange
            long accountId = 1;

            DateTime from = DateTime.Today;
            DateTime to = DateTime.Today.AddDays(1).AddTicks(-1);

            var dbSetMockAccount = CreateAccountDbSetMock();
            var dbSetMockTransfer = CreateDbSetMockTransfer();
            var dbSetMockEntry = CreateDbSetMockEntry();

            _accountRepositoryMock.Setup(r => r.Entities).Returns(dbSetMockAccount.Object);
            _transferRepositoryMock.Setup(r => r.Entities).Returns(dbSetMockTransfer.Object);
            _entryRepositoryMock.Setup(r => r.Entities).Returns(dbSetMockEntry.Object);

            // Act
            var result = _reportService.GetAccountTransactions(accountId, from, to);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Count > 0, "گزارش باید حداقل یک تراکنش داشته باشد");

            Assert.IsTrue(result.All(r => r.CardNumber == "183075302306"));

            _transferRepositoryMock.Verify(r => r.SaveChanges(), Times.Never);
            _entryRepositoryMock.Verify(r => r.SaveChanges(), Times.Never);
            _accountRepositoryMock.Verify(r => r.SaveChanges(), Times.Never);
        }
        [TestMethod]
        public void GetReportwithoutDate_ValidTest()
        {
            // Arrange
            long accountId = 1;

            var dbSetMockAccount = CreateAccountDbSetMock();
            var dbSetMockTransfer = CreateDbSetMockTransfer();
            var dbSetMockEntry = CreateDbSetMockEntry();

            _accountRepositoryMock.Setup(r => r.Entities).Returns(dbSetMockAccount.Object);
            _transferRepositoryMock.Setup(r => r.Entities).Returns(dbSetMockTransfer.Object);
            _entryRepositoryMock.Setup(r => r.Entities).Returns(dbSetMockEntry.Object);

            // Act
            var result = _reportService.GetAccountTransactions(accountId);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Count > 0, "گزارش باید حداقل یک تراکنش داشته باشد");

            Assert.IsTrue(result.All(r => r.CardNumber == "183075302306"));

            _transferRepositoryMock.Verify(r => r.SaveChanges(), Times.Never);
            _entryRepositoryMock.Verify(r => r.SaveChanges(), Times.Never);
            _accountRepositoryMock.Verify(r => r.SaveChanges(), Times.Never);
        }
        [TestMethod]
        public void GetReportwithoutDate_InvalidTest()
        {
            // Arrange
            long accountId = 12;

            var dbSetMockAccount = CreateAccountDbSetMock();
            var dbSetMockTransfer = CreateDbSetMockTransfer();
            var dbSetMockEntry = CreateDbSetMockEntry();

            _accountRepositoryMock.Setup(r => r.Entities).Returns(dbSetMockAccount.Object);
            _transferRepositoryMock.Setup(r => r.Entities).Returns(dbSetMockTransfer.Object);
            _entryRepositoryMock.Setup(r => r.Entities).Returns(dbSetMockEntry.Object);

            // Act
            var result = _reportService.GetAccountTransactions(accountId);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsFalse(result.Count > 0, "گزارش باید حداقل یک تراکنش داشته باشد");

           
        }
    }
}
