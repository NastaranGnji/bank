using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using NuGet.Protocol.Core.Types;
using SimpleBank.Areas.User.Controllers;
using SimpleBank.DataLayer.Entities.User;
using SimpleBank.Service.Services;
using SimpleBank.Service.Services.Interface;
using SimpleBank.Service.ViewModel;

namespace SimpleBank.Test;

[TestClass]
public class UserServiceTests
{
    private Mock<IRepository<User>> _repositoryMock;
    private UserService _userService;
    private UserController _controller;

    [TestInitialize]
    public void Setup()
    {
        _repositoryMock = new Mock<IRepository<User>>();
        _userService = new UserService(_repositoryMock.Object);
        _controller = new UserController(_userService);
    }
   
    private Mock<DbSet<User>> CreateDbSetMock(IEnumerable<User> elements)
    {
        var queryable = elements.AsQueryable();
        var dbSetMock = new Mock<DbSet<User>>();

        dbSetMock.As<IQueryable<User>>().Setup(m => m.Provider).Returns(queryable.Provider);
        dbSetMock.As<IQueryable<User>>().Setup(m => m.Expression).Returns(queryable.Expression);
        dbSetMock.As<IQueryable<User>>().Setup(m => m.ElementType).Returns(queryable.ElementType);
        dbSetMock.As<IQueryable<User>>().Setup(m => m.GetEnumerator()).Returns(queryable.GetEnumerator());

        return dbSetMock;
    }

    //[TestMethod]
    //public void UpdateUser_ValidUser_CallsRepositoryUpdate()
    //{
    //    // Arrange
    //    var user = new User { Id = 1, UserName = "NastaranGanji" };

    //    // داده شبیه‌سازی شده
    //    var users = new List<User>
    //{
    //    new User { Id = 1, UserName = "ExistingUser" }
    //};
    //    var dbSetMock = CreateDbSetMock(users);


    //    _repositoryMock.Setup(r => r.Entities).Returns(dbSetMock.Object); 
    //    var userServiceMock = new Mock<UserService>(_repositoryMock.Object) { CallBase = true };
    //    var serviceMock = new Mock<UserService>() { CallBase = true };

    //    serviceMock
    //        .Setup(s => s.IsExistUserName(It.IsAny<string>(), It.IsAny<long>()))
    //        .Returns(false);

    //    _repositoryMock.Setup(r => r.Update(It.IsAny<User>()));
    //    _repositoryMock.Setup(r => r.SaveChanges());

    //    // Act
    //    _userService.UpdateUser(user);

    //    // Assert
    //    dbSetMock.Verify(r => r.Update(It.Is<User>(u => u.Id ==1 && u.UserName == "NastaranGanji")), Times.Once);
    //}
    #region service Update
    [TestMethod]
    public void UpdateUser_ValidUser_CallsRepositoryUpdate()
    {
        // -------------------------------
        // Arrange
        // -------------------------------

        // نمونه
        var user = new User { Id = 1, UserName = "NastaranGanji" };

        // DbSet
        // 
        var existingUsers = new List<User>
    {
        new User { Id = 1, UserName = "ExistingUser" }
    }.AsQueryable();

        // -------------------------------
        // ایجاد Mock از DbSet<User>
        // -------------------------------
        var dbSetMock = new Mock<DbSet<User>>();
        //اگر بخواهیم
        //LINQ (Where, FirstOrDefault)
        //روی Mock
        //کار کند، باید
        //Mock
        //را به IQueryable
        //تبدیل کنیم و تمام اجزای LINQ را به آن بدهیم.
        //بطور خلای برای کار کردن لینک رو موک موکرا به کویرابل تبدیل میکنیم
       // این ۴ خط Mock DbSet را مثل IQueryable واقعی شبیه‌سازی می‌کنند
        dbSetMock.As<IQueryable<User>>().Setup(m => m.Provider).Returns(existingUsers.Provider);
        dbSetMock.As<IQueryable<User>>().Setup(m => m.Expression).Returns(existingUsers.Expression);
        dbSetMock.As<IQueryable<User>>().Setup(m => m.ElementType).Returns(existingUsers.ElementType);
        dbSetMock.As<IQueryable<User>>().Setup(m => m.GetEnumerator()).Returns(existingUsers.GetEnumerator());

        // -------------------------------
        // ایجاد Mock از Repository
        // -------------------------------

        var repositoryMock = new Mock<IRepository<User>>();

        // تو ریپوزیتوریت هر جا dbset موک 
        //را بگیره
        // Service روی DbSetmock کار کند
        repositoryMock.Setup(r => r.Entities).Returns(dbSetMock.Object);               
        //چون پایگاه داده نداریم میخواد بگه سیوچنجم موکه چون ویده الزلمی نیس
        repositoryMock.Setup(r => r.SaveChanges());                                    
                                                                                       

        // -------------------------------
        // ایجاد Service واقعی با Repository Mock
        // -------------------------------
        var userService = new UserService(repositoryMock.Object);

        // -------------------------------
        // Act: فراخوانی متد واقعی Service
        // -------------------------------
        userService.UpdateUser(user);

        // -------------------------------
        // Assert: بررسی اینکه DbSet.Update فراخوانی شده باشد
        // -------------------------------
        dbSetMock.Verify(
            d => d.Update(It.Is<User>(u => u.Id == 1 && u.UserName == "NastaranGanji")),
            Times.Once // دقیقاً یک بار
        );

        // همچنین SaveChanges روی Repository صدا زده شده است
        repositoryMock.Verify(r => r.SaveChanges(), Times.Once);
    }
    #endregion
    #region Controller Update
    [TestMethod]
    public void UpdateUserController_Test()
    {
        //arrange
        var user=new User() { Id=1,UserName="negar",IsDelete=false};

        var userAll=new List<User> { 
            new User() { Id=1,UserName = "admin",IsDelete=true} ,
            new User() { Id=2,UserName = "ali",IsDelete=true} ,
            new User() { Id=3,UserName = "maryam",IsDelete=true} ,
        }.AsQueryable();
        var dbsetMock=new Mock<DbSet<User>>();
        CreateDbSetMock(userAll);
        var repositoryMock=new Mock<IRepository<User>>();
        repositoryMock.Setup(r => r.Entities).Returns(dbsetMock.Object);
        repositoryMock.Setup(r => r.SaveChanges());
        var serviceMock = new Mock<UserService>(_repositoryMock.Object) { CallBase = false };
        //serviceMock.Setup(s => s.IsExistUserName(It.IsAny<string>(), It.IsAny<long>())).Returns(false);
        //serviceMock.Setup(s => s.UpdateUser(It.IsAny<User>()));

        _controller = new UserController(serviceMock.Object);

        //act
        var result = _controller.UpdateUser(user) as OkObjectResult;

        //    //var options = new DbContextOptionsBuilder<SimpleBankContext>()
        //   .UseInMemoryDatabase("TestDb")
        // .Options;
        //
        //     var context = new SimpleBankContext(options);
        //     context.Users.AddRange(users);
        //     context.SaveChanges();
        //
        //     var repository = new Repository<User>(context);
        //     var userService = new UserService(repository);
        //     _controller = new UserController(userService);

        //
        //


        Assert.IsNotNull(result);
      
        var valResult = result.Value as ActionResultDtoViewModel;
        Assert.IsTrue(valResult.IsSuccess);
        Assert.AreEqual("کاربر با موفقیت ویرایش شد", valResult.Message);
        Assert.AreEqual(200, result.StatusCode);
      
        
    }
    #endregion

}

