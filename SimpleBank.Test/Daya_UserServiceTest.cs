using Microsoft.EntityFrameworkCore;
using Moq;
using SimpleBank.Areas.User.Controllers;
using SimpleBank.DataLayer.Entities;
using SimpleBank.DataLayer.Entities.User;
using SimpleBank.Service.Services;
using SimpleBank.Service.Services.Interface;
using System.Linq.Expressions;

namespace SimpleBank.Test;

[TestClass]
public class Daya_UserServiceTest
{
    private Mock<IRepository<User>> _userRepositoryMock;
    private Mock<IRepository<Account>> _accountRepositoryMock;
    private UserService _userService;


    [TestInitialize]
    public void Setup()
    {
        _userRepositoryMock = new Mock<IRepository<User>>();
        _accountRepositoryMock = new Mock<IRepository<Account>>();
        _userService = new UserService(_userRepositoryMock.Object, _accountRepositoryMock.Object);
    
    }
    private Mock<DbSet<User>> CreateDbSetMock()
    {
        var elements = new List<User> {
            new User() { Id = 1, UserName = "NastaranGanji" , Password="123456",CreatedAt=DateTime.Now ,ModifiedDate=DateTime.Now,IsDelete=false} ,
            new User() { Id = 2, UserName = "NoraAsqari" , Password="741852",CreatedAt=DateTime.Now ,ModifiedDate=DateTime.Now,IsDelete=false} ,
            new User() { Id = 3, UserName = "NegarMohammadi" , Password="369258",CreatedAt=DateTime.Now ,ModifiedDate=DateTime.Now,IsDelete=false} ,
            new User() { Id = 4, UserName = "AliBarzegar" , Password="123987",CreatedAt=DateTime.Now ,ModifiedDate=DateTime.Now,IsDelete=true} ,
        }.AsQueryable();

        var queryable = elements.AsQueryable();
        var dbSetMock = new Mock<DbSet<User>>();

        //dbSetMock.As<IQueryable<User>>().Setup(m => m.Provider).Returns(queryable.Provider);
        //dbSetMock.As<IQueryable<User>>().Setup(m => m.Expression).Returns(queryable.Expression);
        //dbSetMock.As<IQueryable<User>>().Setup(m => m.ElementType).Returns(queryable.ElementType);
        //dbSetMock.As<IQueryable<User>>().Setup(m => m.GetEnumerator()).Returns(queryable.GetEnumerator());

        return dbSetMock;
    }

    #region service SignIn
    [TestMethod]
    public void RegisterUser_CreateAccount_ValidTest()
    {
      
        // Arrange
        var user = new User { Id = 0, UserName = "NastaranEbrahimzadeh" , Password="123456",CreatedAt=DateTime.Now ,ModifiedDate=DateTime.Now,IsDelete=false};
        var dbSetMock = CreateDbSetMock();
        _userRepositoryMock.Setup(r => r.Any(It.IsAny<Expression<Func<User, bool>>>())).Returns(false);
        var userService = new UserService(_userRepositoryMock.Object, _accountRepositoryMock.Object);
        // Act
        var result = _userService.RegisterUser(user);

        // Assert
        Assert.IsTrue(result);

        _userRepositoryMock.Verify(r => r.Add(It.IsAny<User>()), Times.Once);
        _accountRepositoryMock.Verify(r => r.Add(It.IsAny<Account>()), Times.Once);
        _userRepositoryMock.Verify(r => r.SaveChanges(), Times.Once);


    }
    [TestMethod]
    public void RegisterUser_ExsistUserName_invalidTest()
    {

        // Arrange
        var user = new User { Id = 0, UserName = "NastaranGanji", Password = "123456", CreatedAt = DateTime.Now, ModifiedDate = DateTime.Now, IsDelete = false };
        var dbSetMock = CreateDbSetMock();
        _userRepositoryMock.Setup(r => r.Any(It.IsAny<Expression<Func<User, bool>>>())).Returns(true);
        var userService = new UserService(_userRepositoryMock.Object, _accountRepositoryMock.Object);
        // Act
        var result = _userService.RegisterUser(user);

        // Assert
        Assert.IsFalse(result);

        _userRepositoryMock.Verify(r => r.Add(It.IsAny<User>()), Times.Never);
        _accountRepositoryMock.Verify(r => r.Add(It.IsAny<Account>()), Times.Never);
        _userRepositoryMock.Verify(r => r.SaveChanges(), Times.Never);


    }
    #endregion
}
