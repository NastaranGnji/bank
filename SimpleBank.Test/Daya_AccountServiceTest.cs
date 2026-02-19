using Microsoft.EntityFrameworkCore;
using Moq;
using SimpleBank.DataLayer.Entities;
using SimpleBank.Service.Services;
using SimpleBank.Service.Services.Interface;

namespace SimpleBank.Test;

[TestClass]
public class Daya_AccountServiceTest
{
    private Mock<IRepository<Account>> _accountRepositoryMock;
    private Mock<IUserService> _userServiceMock;
    private Service.Services.Interface.AccountService _accountService;


    [TestInitialize]
    public void Setup()
    {
        _accountRepositoryMock = new Mock<IRepository<Account>>();
        _userServiceMock = new Mock<IUserService>();

        _accountService = new Service.Services.Interface.AccountService(_accountRepositoryMock.Object, _userServiceMock.Object);
    }
    private Mock<DbSet<Account>> CreateAccountDbSetMock()
    {
        var elements = new List<Account> {
            new Account() { Id = 1, OwnerId = 7, CardNumber = "183075302306", Balance = 300000000, Currency = "IRR", CreatedAt = DateTime.Now.AddDays(-3), IsDelete = false },
            new Account() { Id = 2, OwnerId = 8, CardNumber = "201232367646", Balance = 4500000000, Currency = "IRR", CreatedAt = DateTime.Now, IsDelete = false },
            new Account() { Id = 3, OwnerId = 9, CardNumber = "609818818831", Balance = 4500000000, Currency = "IRR", CreatedAt = DateTime.Now, IsDelete = true },
            new Account() { Id = 4, OwnerId = 12, CardNumber = "609818818861", Balance = 7500000000, Currency = "IRR", CreatedAt = DateTime.Now, IsDelete = false }
    }.AsQueryable();

        var queryable = elements.AsQueryable();
        var dbSetMock = new Mock<DbSet<Account>>();
        dbSetMock.As<IQueryable<Account>>().Setup(m => m.Provider).Returns(queryable.Provider);
        dbSetMock.As<IQueryable<Account>>().Setup(m => m.Expression).Returns(queryable.Expression);
        dbSetMock.As<IQueryable<Account>>().Setup(m => m.ElementType).Returns(queryable.ElementType);
        dbSetMock.As<IQueryable<Account>>().Setup(m => m.GetEnumerator()).Returns(queryable.GetEnumerator());

        return dbSetMock;
    }

    [TestMethod]
    public void ChangeCardNumber_ValidTest()
    {

        // Arrange
        var account1 = new Account { Id = 1, CardNumber = "183075302306", Balance = 300000000, IsDelete = false };
        var dbSetMock = CreateAccountDbSetMock();
        _accountRepositoryMock.Setup(r => r.Entities).Returns(dbSetMock.Object);
        _userServiceMock.Setup(s => s.GenerateCardNumber()).Returns("609818818561");


        // Act
        var result = _accountService.ChangeCardNumber(account1.Id);

        // Assert
        Assert.IsNotNull(result);
        Assert.IsTrue(result.IsSuccess);
        Assert.AreNotEqual(result.Message, account1.CardNumber);

    }
    [TestMethod]
    public void ChangeCardNumber_InvalidTest()
    {

        // Arrange
        var account1 = new Account { Id = 12, CardNumber = "183075302306", Balance = 300000000, IsDelete = false };
        var dbSetMock = CreateAccountDbSetMock();
        _accountRepositoryMock.Setup(r => r.Entities).Returns(dbSetMock.Object);
        _userServiceMock.Setup(s => s.GenerateCardNumber()).Returns("609814818861");


        // Act
        var result = _accountService.ChangeCardNumber(account1.Id);

        // Assert
        Assert.IsNotNull(result);
        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual("حساب کاربری یافت نشد.", result.Message);

    }
}
