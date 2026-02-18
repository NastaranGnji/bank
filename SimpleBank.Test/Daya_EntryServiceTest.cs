using Microsoft.EntityFrameworkCore;
using Moq;
using SimpleBank.DataLayer.Entities;
using SimpleBank.Service.Enums;
using SimpleBank.Service.Services;
using SimpleBank.Service.Services.Interface;

namespace SimpleBank.Test;

[TestClass]
public class Daya_EntryServiceTest
{
    private Mock<IRepository<Account>> _accountRepositoryMock;
    private Mock<IRepository<Entry>> _entryRepositoryMock;
    private EntryService _entryService;
    [TestInitialize]
    public void Setup()
    {
        _accountRepositoryMock = new Mock<IRepository<Account>>();
        _entryRepositoryMock = new Mock<IRepository<Entry>>();

        _entryService = new EntryService(_accountRepositoryMock.Object, _entryRepositoryMock.Object);
    }
    private Mock<DbSet<Account>> CreateDbSetMock()
    {
        var elements = new List<Account> {
            new Account() { Id = 1, OwnerId = 5, CardNumber = "58921011", Balance = 300000000, Currency = "ریال", CreatedAt = DateTime.Now, IsDelete = false },
            new Account() { Id = 2, OwnerId = 4, CardNumber = "709415", Balance = 4500000000, Currency = "$", CreatedAt = DateTime.Now, IsDelete = false },
            new Account() { Id = 3, OwnerId = 1, CardNumber = "709415", Balance = 4500000000, Currency = "$", CreatedAt = DateTime.Now, IsDelete = true }
    }.AsQueryable();

        var queryable = elements.AsQueryable();
        var dbSetMock = new Mock<DbSet<Account>>();
        dbSetMock.As<IQueryable<Account>>().Setup(m => m.Provider).Returns(queryable.Provider);
        dbSetMock.As<IQueryable<Account>>().Setup(m => m.Expression).Returns(queryable.Expression);
        dbSetMock.As<IQueryable<Account>>().Setup(m => m.ElementType).Returns(queryable.ElementType);
        dbSetMock.As<IQueryable<Account>>().Setup(m => m.GetEnumerator()).Returns(queryable.GetEnumerator());

        return dbSetMock;
    }
    #region service Entry valid
    [TestMethod]
    public void EntryDeposit_ValidTest()
    {

        // Arrange
        long accountId = 1;
        long amount = 2000000;
        var dbSetMock = CreateDbSetMock();
        _accountRepositoryMock.Setup(r => r.Entities).Returns(dbSetMock.Object);

        // Act
        var result = _entryService.CreateEntryByType(accountId, amount, EntryTypeEnum.Deposit);

        // Assert
        Assert.IsNotNull(result);
        Assert.IsTrue(result.IsSuccess);
        _entryRepositoryMock.Verify(r => r.Add(It.IsAny<Entry>()), Times.Once);
        _accountRepositoryMock.Verify(r => r.Update(It.IsAny<Account>()), Times.Once);
        _accountRepositoryMock.Verify(r => r.SaveChanges(), Times.Once);
        _entryRepositoryMock.Verify(r => r.SaveChanges(), Times.Once);
        _accountRepositoryMock.Verify(r => r.Update(It.Is<Account>(u => u.Id == accountId && u.Balance == 302000000)), Times.Once);

    }

    [TestMethod]
    public void EntryWithdraw_ValidTest()
    {

        // Arrange
        long accountId = 2;
        long amount = 500000000;
        var dbSetMock = CreateDbSetMock();
        _accountRepositoryMock.Setup(r => r.Entities).Returns(dbSetMock.Object);

        // Act
        var result = _entryService.CreateEntryByType(accountId, amount, EntryTypeEnum.Withdraw);

        // Assert
        Assert.IsNotNull(result);
        Assert.IsTrue(result.IsSuccess);
        _entryRepositoryMock.Verify(r => r.Add(It.IsAny<Entry>()), Times.Once);
        _accountRepositoryMock.Verify(r => r.Update(It.IsAny<Account>()), Times.Once);
        _accountRepositoryMock.Verify(r => r.SaveChanges(), Times.Once);
        _entryRepositoryMock.Verify(r => r.SaveChanges(), Times.Once);
        _accountRepositoryMock.Verify(r => r.Update(It.Is<Account>(u => u.Id == accountId && u.Balance == 4000000000)), Times.Once);
        _entryRepositoryMock.Verify(r => r.Add(It.Is<Entry>(u => u.AccountId == accountId && u.Amount == -amount)),Times.Once);


    }


    #endregion
    #region service Entry Invalid
    [TestMethod]
    public void EntryDeposit_InvalidTest()
    {

        // Arrange
        long accountId = 3;
        long amount = 2000000;
        var dbSetMock = CreateDbSetMock();
        _accountRepositoryMock.Setup(r => r.Entities).Returns(dbSetMock.Object);

        // Act
        var result = _entryService.CreateEntryByType(accountId, amount, EntryTypeEnum.Deposit);

        // Assert
        Assert.IsNotNull(result);
        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual("حساب پیدا نشد", result.Message);

    }

    [TestMethod]
    public void EntryWithdraw_invalidTest()
    {

        // Arrange
        long accountId = 2;
        long amount = 5500000000;
        var dbSetMock = CreateDbSetMock();
        _accountRepositoryMock.Setup(r => r.Entities).Returns(dbSetMock.Object);

        // Act
        var result = _entryService.CreateEntryByType(accountId, amount, EntryTypeEnum.Withdraw);

        // Assert
        Assert.IsNotNull(result);
        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual("موجودی کافی نیست", result.Message);



    }


    #endregion
}
