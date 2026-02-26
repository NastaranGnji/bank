using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Moq;
using SimpleBank.DataLayer.Entities;
using SimpleBank.DataLayer.Entities.User;
using SimpleBank.Service.Services;
using SimpleBank.Service.Services.Interface;
using System.Configuration;
using System.Linq.Expressions;

namespace SimpleBank.Test;

[TestClass]
public class Daya_AuthServiceTest
{
    private Mock<IRepository<User>> _userRepositoryMock;
    private Mock<IUserService> _userServiceMock;
    private Mock<IConfiguration> _configurationServiceMock;
    private AuthService _authService;


    [TestInitialize]
    public void Setup()
    {
        _userRepositoryMock = new Mock<IRepository<User>>();
        _userServiceMock = new Mock<IUserService>();
        _configurationServiceMock = new Mock<IConfiguration>();
        _configurationServiceMock.Setup(c => c["JwtSettings:SecretKey"]).Returns("ThisIsAReallyLongSecretKeyForJwt123456");
        _configurationServiceMock.Setup(c => c["JwtSettings:Issuer"]).Returns("http://localhost:5242");

        _authService = new AuthService(   _userRepositoryMock.Object, _userServiceMock.Object ,_configurationServiceMock.Object );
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
        dbSetMock.As<IQueryable<User>>().Setup(m => m.Provider).Returns(queryable.Provider);
        dbSetMock.As<IQueryable<User>>().Setup(m => m.Expression).Returns(queryable.Expression);
        dbSetMock.As<IQueryable<User>>().Setup(m => m.ElementType).Returns(queryable.ElementType);
        dbSetMock.As<IQueryable<User>>().Setup(m => m.GetEnumerator()).Returns(queryable.GetEnumerator());

        return dbSetMock;
    }

    #region service Auth
    [TestMethod]
    public void LoginUser_ValidTest()
    {
      
        // Arrange
        var user = new User { UserName = "NastaranGanji", Password="123456"};
        var dbSetMock = CreateDbSetMock();
        _userRepositoryMock.Setup(r => r.Entities).Returns(dbSetMock.Object);
        _userServiceMock.Setup(s => s.HashPassword(It.IsAny<string>())).Returns("123456");

        // Act
        var result = _authService.Login(user.UserName,user.Password) ;

        // Assert
        Assert.IsNotNull(result);
        Assert.IsTrue(result.Success);
        Assert.IsFalse(string.IsNullOrEmpty(result.Token));

    }



    [TestMethod]
    public void LoginUser_InvalidTest()
    {

        // Arrange
        var user = new User { UserName = "Nastaran", Password = "654321" };
        var dbSetMock = CreateDbSetMock();
        _userRepositoryMock.Setup(r => r.Entities).Returns(dbSetMock.Object);
        _userServiceMock.Setup(s => s.HashPassword(It.IsAny<string>())).Returns("123456");

        // Act
        var result = _authService.Login(user.UserName, user.Password);

        // Assert
        Assert.IsNotNull(result);
        Assert.IsFalse(result.Success);
        Assert.AreEqual("نام کاربری یا رمز عبور اشتباه است", result.Error);
        Assert.IsTrue(string.IsNullOrEmpty(result.Token));

    }
    #endregion
}
