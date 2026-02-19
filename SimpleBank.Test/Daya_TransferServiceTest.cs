using Microsoft.EntityFrameworkCore;
using Moq;
using SimpleBank.DataLayer.Entities;
using SimpleBank.Service.Enums;
using SimpleBank.Service.Services;
using SimpleBank.Service.Services.Interface;
using System.Security.Cryptography.Xml;

namespace SimpleBank.Test;

[TestClass]
public class Daya_TransferServiceTest
{

    private Mock<IRepository<Account>> _accountRepositoryMock;
    private Mock<IRepository<Transfer>> _transferRepositoryMock;
    private TransferService _transferService;
    [TestInitialize]
    public void Setup()
    {
        _accountRepositoryMock = new Mock<IRepository<Account>>();
        _transferRepositoryMock = new Mock<IRepository<Transfer>>();

        _transferService = new TransferService(_accountRepositoryMock.Object, _transferRepositoryMock.Object);
    }
    private Mock<DbSet<Account>> CreateDbSetMock()
    {
        var elements = new List<Account> {
            new Account() { Id = 1, OwnerId = 7, CardNumber = "183075302306", Balance = 300000000, Currency = "IRR", CreatedAt = DateTime.Now, IsDelete = false },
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
        var elements = new List<Transfer> {
            new Transfer() { Id = 1, FromAccountId = 1, ToAccountId = 2, Amount = 100000000, Status = 2, CreatedAt = DateTime.Now.AddHours(-3), IsDelete = false },
            new Transfer() { Id = 2, FromAccountId = 2, ToAccountId = 4, Amount = 500000000, Status = 1, CreatedAt = DateTime.Now.AddHours(+3), IsDelete = false }
             }.AsQueryable();

        var queryable = elements.AsQueryable();
        var dbSetMock = new Mock<DbSet<Transfer>>();
        dbSetMock.As<IQueryable<Transfer>>().Setup(m => m.Provider).Returns(queryable.Provider);
        dbSetMock.As<IQueryable<Transfer>>().Setup(m => m.Expression).Returns(queryable.Expression);
        dbSetMock.As<IQueryable<Transfer>>().Setup(m => m.ElementType).Returns(queryable.ElementType);
        dbSetMock.As<IQueryable<Transfer>>().Setup(m => m.GetEnumerator()).Returns(queryable.GetEnumerator());

        return dbSetMock;
    }
    [TestMethod]
    public void CreateTransferInitialApproval_ValidTest()
    {

        // Arrange
        string toCardNumber = "201232367646";
        long fromAccountId = 1;
        long amount =100000000;
        var dbSetMock = CreateDbSetMock();
        var dbSetMockTransfer = CreateDbSetMockTransfer();
        _accountRepositoryMock.Setup(r => r.Entities).Returns(dbSetMock.Object);
        _transferRepositoryMock.Setup(r => r.Entities).Returns(dbSetMockTransfer.Object);

        // Act
        var result = _transferService.CreateTransfer(toCardNumber, fromAccountId, amount);

        // Assert
        Assert.IsNotNull(result);
        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual("انتقال ثبت شد و در انتظار تایید نهایی است" ,result.Message);
        _transferRepositoryMock.Verify(r => r.Add(It.IsAny<Transfer>()), Times.Once);
        _transferRepositoryMock.Verify(r => r.SaveChanges(), Times.Once);
        _transferRepositoryMock.Verify(r => r.Add(It.Is<Transfer>(u => u.Status == 1 && u.Amount == amount)), Times.Once);

    }
    [TestMethod]
    public void CreateTransferInitialApproval_InvalidTest()
    {

        // Arrange
        string toCardNumber = "183075302306";
        long fromAccountId = 2;
        long amount = 4100000000;
        var dbSetMock = CreateDbSetMock();
        var dbSetMockTransfer = CreateDbSetMockTransfer();
        _accountRepositoryMock.Setup(r => r.Entities).Returns(dbSetMock.Object);
        _transferRepositoryMock.Setup(r => r.Entities).Returns(dbSetMockTransfer.Object);

        // Act
        var result = _transferService.CreateTransfer(toCardNumber, fromAccountId, amount);

        // Assert
        Assert.IsNotNull(result);
        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual("موجودی کافی نیست", result.Message);
        _transferRepositoryMock.Verify(r => r.Add(It.IsAny<Transfer>()), Times.Never);
        _transferRepositoryMock.Verify(r => r.SaveChanges(), Times.Never);

    }
    [TestMethod]
    public void CreateTransferInitialApprovalSameAccount_InvalidTest()
    {

        // Arrange
        string toCardNumber = "201232367646";
        long fromAccountId = 2;
        long amount = 4100000000;
        var dbSetMock = CreateDbSetMock();
        var dbSetMockTransfer = CreateDbSetMockTransfer();
        _accountRepositoryMock.Setup(r => r.Entities).Returns(dbSetMock.Object);
        _transferRepositoryMock.Setup(r => r.Entities).Returns(dbSetMockTransfer.Object);

        // Act
        var result = _transferService.CreateTransfer(toCardNumber, fromAccountId, amount);

        // Assert
        Assert.IsNotNull(result);
        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual("حساب مبدا و مقصد نمیتواند مشابه باشد", result.Message);
        _transferRepositoryMock.Verify(r => r.Add(It.IsAny<Transfer>()), Times.Never);
        _transferRepositoryMock.Verify(r => r.SaveChanges(), Times.Never);

    }

    [TestMethod]
    public void GetById_ValidTest()
    {

        // Arrange
        long transferId = 2;
     
        var dbSetMockTransfer = CreateDbSetMockTransfer();
        _transferRepositoryMock.Setup(r => r.Entities).Returns(dbSetMockTransfer.Object);

        // Act
        var result = _transferService.GetTransferById(transferId);

        // Assert
        Assert.IsNotNull(result);
        
        Assert.AreEqual(result.Id, transferId);

    }
    [TestMethod]
    public void GetById_InvalidTest()
    {

        // Arrange
        long transferId = 87;

        var dbSetMockTransfer = CreateDbSetMockTransfer();
        _transferRepositoryMock.Setup(r => r.Entities).Returns(dbSetMockTransfer.Object);

        // Act
        var result = _transferService.GetTransferById(transferId);

        // Assert
        Assert.IsNull(result);

    }

    #region job
    [TestMethod]
    public void FinalizePendingTransfers_ValidTest()
    {
 
        // Arrange
        var accounts = new List<Account>{
        new Account { Id = 1, Balance = 300000000, CardNumber = "183075302306", IsDelete = false },
        new Account { Id = 2, Balance = 450000000, CardNumber = "201232367646", IsDelete = false }
    };

        var transfers = new List<Transfer> {
        new Transfer { Id = 1, FromAccountId = 1, ToAccountId = 2, Amount = 100000000,Status = (int)TransferStatusEnum.InitialApproval, CreatedAt = DateTime.Now.AddHours(-5), IsDelete = false  },
        new Transfer {Id = 2, FromAccountId = 2,ToAccountId = 1, Amount = 50000000,Status = (int)TransferStatusEnum.InitialApproval, CreatedAt = DateTime.Now.AddHours(-7), IsDelete = false }
    };
        Mock<DbSet<Account>> CreateAccountDbSetMock(List<Account> list)
        {
            var queryable = list.AsQueryable();
            var dbSetMock = new Mock<DbSet<Account>>();
            dbSetMock.As<IQueryable<Account>>().Setup(m => m.Provider).Returns(queryable.Provider);
            dbSetMock.As<IQueryable<Account>>().Setup(m => m.Expression).Returns(queryable.Expression);
            dbSetMock.As<IQueryable<Account>>().Setup(m => m.ElementType).Returns(queryable.ElementType);
            dbSetMock.As<IQueryable<Account>>().Setup(m => m.GetEnumerator()).Returns(queryable.GetEnumerator());
            dbSetMock.Setup(d => d.Update(It.IsAny<Account>()));
            return dbSetMock;
        }

        Mock<DbSet<Transfer>> CreateTransferDbSetMock(List<Transfer> list)
        {
            var queryable = list.AsQueryable();
            var dbSetMock = new Mock<DbSet<Transfer>>();
            dbSetMock.As<IQueryable<Transfer>>().Setup(m => m.Provider).Returns(queryable.Provider);
            dbSetMock.As<IQueryable<Transfer>>().Setup(m => m.Expression).Returns(queryable.Expression);
            dbSetMock.As<IQueryable<Transfer>>().Setup(m => m.ElementType).Returns(queryable.ElementType);
            dbSetMock.As<IQueryable<Transfer>>().Setup(m => m.GetEnumerator()).Returns(queryable.GetEnumerator());
            dbSetMock.Setup(d => d.Update(It.IsAny<Transfer>()));
            return dbSetMock;
        }

        var dbSetMockAccount = CreateAccountDbSetMock(accounts);
        var dbSetMockTransfer = CreateTransferDbSetMock(transfers);

        _accountRepositoryMock.Setup(r => r.Entities).Returns(dbSetMockAccount.Object);
        _transferRepositoryMock.Setup(r => r.Entities).Returns(dbSetMockTransfer.Object);

        // Act
        _transferService.FinalizePendingTransfers();

        // Assert
        Assert.AreEqual(200000000, accounts.First(a => a.Id == 1).Balance); 
        Assert.AreEqual(550000000, accounts.First(a => a.Id == 2).Balance); 

        _accountRepositoryMock.Verify(r => r.Update(It.IsAny<Account>()), Times.Exactly(2));
        _transferRepositoryMock.Verify(r => r.Update(It.IsAny<Transfer>()), Times.Once);

        _accountRepositoryMock.Verify(r => r.SaveChanges(), Times.Once);
        _transferRepositoryMock.Verify(r => r.SaveChanges(), Times.Once);
    }

    [TestMethod]
    public void FinalizePendingTransfers_InvalidTest()
    {
        // Arrange
        var accounts = new List<Account>{
        new Account { Id = 1, Balance = 50000000, CardNumber = "183075302306", IsDelete = false },
        new Account { Id = 2, Balance = 450000000, CardNumber = "201232367646", IsDelete = false }
    };

        var transfers = new List<Transfer> {
        new Transfer { Id = 1, FromAccountId = 1, ToAccountId = 2, Amount = 100000000,Status = (int)TransferStatusEnum.InitialApproval,CreatedAt = DateTime.Now.AddHours(-5),   IsDelete = false },
        new Transfer { Id = 2, FromAccountId = 2, ToAccountId = 1, Amount = 50000000, Status = (int)TransferStatusEnum.InitialApproval, CreatedAt = DateTime.Now.AddHours(-7), IsDelete = false }
         };

        Mock<DbSet<Account>> CreateAccountDbSetMock(List<Account> list)
        {
            var queryable = list.AsQueryable();
            var dbSetMock = new Mock<DbSet<Account>>();
            dbSetMock.As<IQueryable<Account>>().Setup(m => m.Provider).Returns(queryable.Provider);
            dbSetMock.As<IQueryable<Account>>().Setup(m => m.Expression).Returns(queryable.Expression);
            dbSetMock.As<IQueryable<Account>>().Setup(m => m.ElementType).Returns(queryable.ElementType);
            dbSetMock.As<IQueryable<Account>>().Setup(m => m.GetEnumerator()).Returns(queryable.GetEnumerator());
            dbSetMock.Setup(d => d.Update(It.IsAny<Account>()));
            return dbSetMock;
        }

        Mock<DbSet<Transfer>> CreateTransferDbSetMock(List<Transfer> list)
        {
            var queryable = list.AsQueryable();
            var dbSetMock = new Mock<DbSet<Transfer>>();
            dbSetMock.As<IQueryable<Transfer>>().Setup(m => m.Provider).Returns(queryable.Provider);
            dbSetMock.As<IQueryable<Transfer>>().Setup(m => m.Expression).Returns(queryable.Expression);
            dbSetMock.As<IQueryable<Transfer>>().Setup(m => m.ElementType).Returns(queryable.ElementType);
            dbSetMock.As<IQueryable<Transfer>>().Setup(m => m.GetEnumerator()).Returns(queryable.GetEnumerator());
            dbSetMock.Setup(d => d.Update(It.IsAny<Transfer>()));
            return dbSetMock;
        }

        var dbSetMockAccount = CreateAccountDbSetMock(accounts);
        var dbSetMockTransfer = CreateTransferDbSetMock(transfers);

        _accountRepositoryMock.Setup(r => r.Entities).Returns(dbSetMockAccount.Object);
        _transferRepositoryMock.Setup(r => r.Entities).Returns(dbSetMockTransfer.Object);

        // Act
        _transferService.FinalizePendingTransfers();

        // Assert
        Assert.AreEqual(50000000, accounts.First(a => a.Id == 1).Balance);
        Assert.AreEqual(450000000, accounts.First(a => a.Id == 2).Balance);
        Assert.AreEqual((int)TransferStatusEnum.InitialApproval, transfers.First(t => t.Id == 1).Status);
        Assert.AreEqual((int)TransferStatusEnum.InitialApproval, transfers.First(t => t.Id == 2).Status);

        _accountRepositoryMock.Verify(r => r.Update(It.IsAny<Account>()), Times.Never);
        _transferRepositoryMock.Verify(r => r.Update(It.IsAny<Transfer>()), Times.Never);
        _accountRepositoryMock.Verify(r => r.SaveChanges(), Times.Never);
        _transferRepositoryMock.Verify(r => r.SaveChanges(), Times.Never);
    }

    #endregion
}
