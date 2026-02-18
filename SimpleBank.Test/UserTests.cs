using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Testing.Platform.Extensions.Messages;
using Moq;
using SimpleBank.Areas.User.Controllers;
using SimpleBank.DataLayer.Context;
using SimpleBank.DataLayer.Entities;
using SimpleBank.DataLayer.Entities.User;
using SimpleBank.Service.Services;
using SimpleBank.Service.Services.Interface;
using SimpleBank.Service.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.ApplicationInsights.MetricDimensionNames.TelemetryContext;
using User = SimpleBank.DataLayer.Entities.User.User;


namespace SimpleBank.Test
{
    [TestClass]
    public class UserTests
    {

        private UserService _service;
        private SimpleBankContext _context;
        private Mock<IUserService> _userServiceMock; 
        private UserController _controller;
        private Mock<IRepository<User>> _repositoryMock;
        private Mock<IRepository<Account>> _accountRepositoryMock;
        private UserService _userService;
        [TestInitialize]
        public void Setup()
        {
            _userServiceMock = new Mock<IUserService>();
            _controller = new UserController(_userServiceMock.Object);
            var options = new DbContextOptionsBuilder<SimpleBankContext>()
                   .UseInMemoryDatabase(databaseName: "TestDb")
                   .Options;

            _context = new SimpleBankContext(options);
            _repositoryMock = new Mock<IRepository<User>>();
            _accountRepositoryMock = new Mock<IRepository<Account>>();

            _userService = new UserService(_repositoryMock.Object, _accountRepositoryMock.Object);
        }
        //    // ------------------------- // 1️⃣ ModelState نامعتبر // -------------------------
        [TestMethod]
        public void CreateUser_ValidModel_ReturnsCreated()
        {
            // Arrange
            var user = new DataLayer.Entities.User.User()
            {
                Id = 1,   // مهم است چون در CreatedAtAction استفاده می‌شود
                UserName = "nastaran",
                Password = "123456",
                CreatedAt = DateTime.Now,
                IsDelete = false
            };

            _userServiceMock
                .Setup(s => s.CreateUser(It.IsAny<SimpleBank.DataLayer.Entities.User.User>()))
                .Returns(user);


            // Act
            var result = _controller.CreateUser(user);

            // Assert
            Assert.IsInstanceOfType(result, typeof(CreatedAtActionResult));
        }
        [TestMethod]
        public void CreateUser_DebugService()
        {
            // Arrange
            //var options = new DbContextOptionsBuilder<SimpleBankContext>() // برای دیتابیس تست
            //    .UseInMemoryDatabase(databaseName: "TestDb")
            //    .Options;
            // برای دیتابیس واقعی
            var options = new DbContextOptionsBuilder<SimpleBankContext>()
    .UseSqlServer("Data Source=DESKTOP-81EEN1E; Initial Catalog=SimpleBank; User Id=gnji; Password=123456; TrustServerCertificate=True;")
    .Options;

            var context = new SimpleBankContext(options);
            //var realService = new UserService(context);

            _repositoryMock = new Mock<IRepository<User>>();

            // سرویس واقعی با Repository Mock
            _userService = new UserService(_repositoryMock.Object, _accountRepositoryMock.Object);
            var controller = new UserController(_userService);

            var user = new User()
            {
                UserName = "nastaran",
                Password = "123456",
                CreatedAt = DateTime.Now,
                IsDelete = false
            };

            // Act
            var result = controller.CreateUser(user);

            // اینجا breakpoint بگذار داخل CreateUser سرویس
        }
        //[TestMethod]
        //public void LoginUserTest()
        //{
        //    // Arrange
        //    var userName = "nastaran";
        //    var password = "123456";
            


        //    // Act
        //    var result = _controller.LoginUser(userName,password);

        //    // Assert
        //    Assert.IsInstanceOfType(result, typeof());
        //}


        [TestMethod]
        public void LoginUser_WhenUserExists_ReturnsPartialView()
        {
            // Arrange
            var userName = "nastaran";
            var password = "123456";

            var fakeUser = new User
            {
                UserName = userName,
                Password = password
            };

            var userServiceMock = new Mock<IUserService>();
            userServiceMock
                .Setup(x => x.GetUserByUserNameAndPassword(userName, password))
                .Returns(fakeUser);

            var controller = new UserController(userServiceMock.Object);

            // Act
            var result = controller.LoginUser(userName, password);

            // Assert
            Assert.IsInstanceOfType(result, typeof(PartialViewResult));

            var viewResult = result as PartialViewResult;
            Assert.IsNotNull(viewResult);
            Assert.AreEqual(fakeUser, viewResult.Model);
        }
        [TestMethod]
        public void LoginUser_WhenUserDoesNotExist_ReturnsJsonError()
        {
            // Arrange
            var userName = "nastaran";
            var password = "654321";

            var userServiceMock = new Mock<IUserService>();
            userServiceMock
                .Setup(x => x.GetUserByUserNameAndPassword(userName, password))
                .Returns((User)null);
         

            var controller = new UserController(userServiceMock.Object);

            // Act
            var result = controller.LoginUser(userName, password);

            // Assert
            Assert.IsInstanceOfType(result, typeof(JsonResult));

            var jsonResult = result as JsonResult;
            Assert.IsNotNull(jsonResult);
            Assert.AreEqual("Error", jsonResult.Value);

            Assert.IsFalse(controller.ModelState.IsValid);
        }

        #region Update

        [TestMethod]
        public void UpdateUser_ValidUser_CallsUpdateUser()
        {
            // Arrange
            var user = new User
            {
                Id = 6,
                UserName = "nastaran",
                Password = "123456",
                ModifiedDate = DateTime.Now,
                CreatedAt = DateTime.Now,
                IsDelete= false
            };

            _userServiceMock
                .Setup(s => s.IsExistUserName(user.UserName, user.Id))
                .Returns(false);

            _userServiceMock
                .Setup(s => s.UpdateUser(It.IsAny<User>()));

            // Act
            var result = _controller.UpdateUser(user);

            // Assert
            _userServiceMock.Verify(
                s => s.UpdateUser(It.Is<User>(u => u.Id == 6)),
                Times.Once);

            Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        }

        [TestMethod]
        public void UpdateUser_AllScenarios_InMemory()
        {

            // اضافه کردن چند کاربر تستی
            _context.Users.AddRange(
                new User { Id = 1, UserName = "existingUser1", Password = "123", CreatedAt = DateTime.Now, ModifiedDate = DateTime.Now, IsDelete = false },
                new User { Id = 2, UserName = "existingUser2", Password = "123", CreatedAt = DateTime.Now, ModifiedDate = DateTime.Now, IsDelete = false }
            );
            _context.SaveChanges();

            //_service = new UserService(_context);
            _controller = new UserController(_userService);
            // ---------- سناریو 1: user == null ----------
            var result1 = _controller.UpdateUser(null);
            var okResult1 = result1 as OkObjectResult;
            var value = okResult1.Value as ActionResultDtoViewModel;

            Assert.IsNotNull(value);
            Assert.IsFalse(value.IsSuccess);
            Assert.AreEqual("اطلاعات کاربر نامعتبر است", value.Message);


            // ---------- سناریو 2: user.Id <= 0 ----------
            var invalidUser = new User { Id = 0, UserName = "x" };
            var result2 = _controller.UpdateUser(invalidUser);
            var okResult2 = result2 as OkObjectResult;
            var value2 = okResult2.Value as ActionResultDtoViewModel;
            Assert.IsNotNull(value2);
            Assert.IsFalse(value2.IsSuccess);
            Assert.AreEqual("اطلاعات کاربر نامعتبر است", value2.Message);

            // ---------- سناریو 3: UserName تکراری ----------
            var duplicateUser = new User { Id = 1, UserName = "existingUser2" };
            var result3 = _controller.UpdateUser(duplicateUser);
            var okResult3 = result3 as OkObjectResult;
            var value3 = okResult3.Value as ActionResultDtoViewModel;
            Assert.IsNotNull(value3);
            Assert.IsFalse(value3.IsSuccess);
            Assert.AreEqual("نام کاربری تکراری است", value3.Message);

            // ---------- سناریو 4: Update موفق ----------
            var validUser = new User { Id = 1, UserName = "updatedUser",Password="123456" };
            var result4 = _controller.UpdateUser(validUser);
            var okResult4 = result4 as OkObjectResult;
            var value4 = okResult4.Value as ActionResultDtoViewModel;
            Assert.IsNotNull(value4);
            Assert.IsTrue(value4.IsSuccess);
            Assert.AreEqual("کاربر با موفقیت ویرایش شد", value4.Message);

            // بررسی تغییر واقعی در دیتابیس
            long id = 1;
            var dbUser = _context.Users.Find(id);
            Assert.AreEqual("updatedUser", dbUser.UserName);
        }


        #endregion

        #region Remove
        [TestMethod]
        public void RemoveUser_Test()
        {
            
            _context.Users.AddRange(
                new User { Id = 1, UserName = "existingUser1", Password = "123", CreatedAt = DateTime.Now, ModifiedDate = DateTime.Now, IsDelete = false },
                new User { Id = 2, UserName = "existingUser2", Password = "123", CreatedAt = DateTime.Now, ModifiedDate = DateTime.Now, IsDelete = false }
            );
            _context.SaveChanges();

            //_service = new UserService(_context);
            _controller = new UserController(_userService);

            //1
            long id = 1;
            var result = _controller.RemoveUser(id);
            Assert.IsInstanceOfType(result, typeof(JsonResult));
            var jsonResult = result as JsonResult;
            Assert.IsNotNull(jsonResult);
            Assert.AreEqual("Success", jsonResult.Value);
            var dbUser = _context.Users.Find(id);
            Assert.IsTrue(dbUser.IsDelete);
            ///2

            id = 0;
            var result2 = _controller.RemoveUser(id);
            Assert.IsInstanceOfType(result2, typeof(JsonResult));
            var jsonResult2 = result2 as JsonResult;
            Assert.IsNotNull(jsonResult2);
            Assert.AreEqual("Error", jsonResult2.Value);
        }
        #endregion


        [TestMethod]
        public void UpdateUserServiceMock()
        {
            // Arrange
            var user = new User
            {
                Id = 6,
                UserName = "NastaranGanji",
                Password = "123456",
                ModifiedDate = DateTime.Now,
                CreatedAt = DateTime.Now,
                IsDelete = false
            };

            // mock وابستگی‌های سرویس
            var repoMock = new Mock<IUserService>();

            // ساخت Partial Mock از خود سرویس
            var userServiceMock = new Mock<UserService>(repoMock.Object)
            {
                CallBase = true
            };

            // فقط این متد را Mock می‌کنیم
            userServiceMock
                .Setup(s => s.IsExistUserName(user.UserName, user.Id))
                .Returns(false);

            var controller = new UserController(userServiceMock.Object);

            // Act
            var result = controller.UpdateUser(user);

            // Assert
            userServiceMock.Verify(
                s => s.UpdateUser(It.Is<User>(u => u.Id == 6)),
                Times.Once);

            Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        }





        [TestMethod]
        public void CreateUser_ValidModel_ReturnsCreatedAtAction()
        {

            // Arrange
            var user = new DataLayer.Entities.User.User { Id = 1 };
            //Act
            var result = _controller.CreateUser(user);
            // Assert
            var createdResult = result as CreatedAtActionResult;
            Assert.IsNotNull(createdResult); Assert.AreEqual("GetCustomer", createdResult.ActionName);
            Assert.AreEqual(user, createdResult.Value);
            // بررسی اینکه سرویس صدا زده شده
            _userServiceMock.Verify(x => x.CreateUser(user), Times.Once);
        }
    }


}
