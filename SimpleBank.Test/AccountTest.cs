using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Moq;
using Newtonsoft.Json;
using SimpleBank.Areas.User;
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

namespace SimpleBank.Test
{
    [TestClass]
    public class AccountTest
    {
        #region Constractor
        private Service.Services.AccountService _accountService;
        private UserService _userService;
        private Mock<Service.Services.IAccountService> _mockAccountService;
        private Mock<IUserService> _mockUserService;
        private AccountController _accountControllerMock;
        private AccountController _accountController;
        private SimpleBankContext _context;
        private Mock<IRepository<User>> _repositoryMock;
        private Mock<IRepository<Account>> _accountRepositorMock;
    
        [TestInitialize]
        public void Setup()
        {

            //        var options = new DbContextOptionsBuilder<SimpleBankContext>()
            //.UseSqlServer("Data Source=DESKTOP-81EEN1E; Initial Catalog=SimpleBank; User Id=gnji; Password=123456; TrustServerCertificate=True;")
            //.Options;
            var options = new DbContextOptionsBuilder<SimpleBankContext>()
                .UseInMemoryDatabase(databaseName: "TestDb")
                .Options;

            _context = new SimpleBankContext(options);
            _accountService = new Service.Services.AccountService(_context);
            // _userService = new UserService(_context);
            _repositoryMock = new Mock<IRepository<User>>();
            _accountRepositorMock = new Mock<IRepository<Account>>();
            _userService = new UserService(_repositoryMock.Object, _accountRepositorMock.Object);
            _mockAccountService = new Mock<Service.Services.IAccountService>();
            _mockUserService = new Mock<IUserService>();
            _accountControllerMock = new AccountController(_mockAccountService.Object, _mockUserService.Object);
            _accountController = new AccountController(_accountService,_userService);
            
        }

        #endregion
        #region Create
        [TestMethod]
        public void CreateAccountService_Test()
        {
            _context.Users.AddRange(
                new User { Id = 1, UserName = "existingUser1",Password="123456" },
                new User { Id = 2, UserName = "existingUser2", Password = "123456" }
            );
            _context.SaveChanges();

            var account = new Account()
            {
                OwnerId = 1,
                CardNumber = "58921011",
                Balance = 10,
                Currency = "ریال",
                CreatedAt = DateTime.Now,
                IsDelete = false,
            };

            var userRepository = new Repository<User>(_context);
            var accountRepository = new Repository<Account>(_context);
            var userService = new UserService(userRepository,accountRepository);
            var controller = new AccountController(_accountService, userService); 

            // Act
            var result = controller.CreateAccount(account);

            // Assert
            var resultOkObject = result as OkObjectResult;
            var resultValue = resultOkObject.Value as ActionResultDtoViewModel;

            Assert.IsNotNull(resultValue);
            Assert.IsTrue(resultValue.IsSuccess);
            Assert.AreEqual("اطلاعات با موفقیت ذخیره شد", resultValue.Message);

            // تست کاربر ناموجود
            var accountWithoutUser = new Account()
            {
                OwnerId = 10,
                CardNumber = "58921011",
                Balance = 10,
                Currency = "ریال",
                CreatedAt = DateTime.Now,
                IsDelete = false,
            };

            var result2 = controller.CreateAccount(accountWithoutUser);
            var resultValue2 = (result2 as OkObjectResult).Value as ActionResultDtoViewModel;

            Assert.IsNotNull(resultValue2);
            Assert.IsFalse(resultValue2.IsSuccess);
            Assert.AreEqual("یوزر ثبت نشده است.", resultValue2.Message);
        }


        [TestMethod]
        public void CreateAccountErrorService_Test()
        {
            // Arrange
            var account = new Account();

            //act
            var result = _accountControllerMock.CreateAccount(account);
            //Aaaert

            var resultOkObject = result as OkObjectResult;
            var resultValue = resultOkObject.Value as ActionResultDtoViewModel;
            Assert.IsNotNull(resultValue);
            Assert.IsFalse(resultValue.IsSuccess);
            Assert.AreEqual(resultValue.Message, "اطلاعات نامعتبر است.");

        }
        #endregion
        #region Update
        [TestMethod]
        public void UpdateAccountService_Test()
        {
            // Arrange
            _context.AddRange(
            new Account() { Id = 1, OwnerId = 6, CardNumber = "58921011", Balance = 10, Currency = "ریال", CreatedAt = DateTime.Now, IsDelete = false },
            new Account() { Id = 2, OwnerId = 6, CardNumber = "709415", Balance = 45, Currency = "$", CreatedAt = DateTime.Now, IsDelete = false });
            _context.SaveChanges();
            var account = new Account()
            {
                Id =5,
                OwnerId = 6,
                CardNumber = "54788",
                Balance = 111111,
                Currency = "ریال",
                CreatedAt = DateTime.Now,
                IsDelete = false,
            };
            try {
            //act
            var result = _accountController.UpdateAccount(account);
            //Aaaert

            var resultOkObject = result as OkObjectResult;
            var resultValue = resultOkObject.Value as ActionResultDtoViewModel;
            Assert.IsNotNull(resultValue);
            Assert.IsTrue(resultValue.IsSuccess);
            Assert.AreEqual(resultValue.Message, "اطلاعات با موفقیت ویرایش شد");
            long id = 1;
            var dbAccounts = _context.Accounts.Find(id);
            Assert.AreEqual(111111, dbAccounts.Balance);
            }
            catch (Exception ex)
            {
                Assert.AreEqual("Account not found", ex.Message);
            }
        }



        #endregion
        #region Remove
        [TestMethod]
        public void RemoveAccountService_Test()
        {
            // Arrange
          
            _context.AddRange(
            new Account() { Id = 1, OwnerId = 5, CardNumber = "58921011", Balance = 10, Currency = "ریال", CreatedAt = DateTime.Now, IsDelete = false },
            new Account() { Id = 2, OwnerId = 4, CardNumber = "709415", Balance = 45, Currency = "$", CreatedAt = DateTime.Now, IsDelete = false });
            _context.SaveChanges();
            long accountId = 2;
            try
            {
                //act
                var result = _accountController.RemoveAccount(accountId);
                //Aaaert

                var resultOkObject = result as OkObjectResult;
                var resultValue = resultOkObject.Value as ActionResultDtoViewModel;
                Assert.IsNotNull(resultValue);
                Assert.IsTrue(resultValue.IsSuccess);
                Assert.AreEqual(resultValue.Message, "اطلاعات با موفقیت حذف شد");
            
                var dbAccounts = _context.Accounts.Find(accountId);
                Assert.AreEqual(true, dbAccounts.IsDelete);
            }
            catch (Exception ex)
            {
                Assert.AreEqual("Account not found", ex.Message);
            }
        }



        #endregion

        #region Get
        [TestMethod]
        public void GetAll_Test()
        {
            // Arrange
            _context.Users.AddRange(
                new User { Id = 1, UserName = "existingUser1", Password = "123", CreatedAt = DateTime.Now, ModifiedDate = DateTime.Now, IsDelete = false },
                new User { Id = 2, UserName = "existingUser2", Password = "123", CreatedAt = DateTime.Now, ModifiedDate = DateTime.Now, IsDelete = false }
            );
            var accounts = new List<Account>
    {
         new Account() { Id = 1, OwnerId = 2, CardNumber = "58921011", Balance = 10, Currency = "ریال", CreatedAt = DateTime.Now, IsDelete = false },
            new Account() { Id = 2, OwnerId =1, CardNumber = "709415", Balance = 45, Currency = "$", CreatedAt = DateTime.Now, IsDelete = false }

        };
            _context.Accounts.AddRange(accounts);
            _context.SaveChanges();
            
            // Act
            var result = _accountController.GetAll() as ViewResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.IsNotNull(result.Model);

            var model = result.Model as List<Account>;
            Assert.AreEqual(2, model.Count);
        }
        [TestMethod]
        public void GetById_Test()
        {
            // Arrange
            _context.Users.AddRange(
                new User { Id = 1, UserName = "existingUser1", Password = "123", CreatedAt = DateTime.Now, ModifiedDate = DateTime.Now, IsDelete = false },
                new User { Id = 2, UserName = "existingUser2", Password = "123", CreatedAt = DateTime.Now, ModifiedDate = DateTime.Now, IsDelete = false }
            );
            var accounts = new List<Account>
    {
         new Account() { Id = 1, OwnerId = 2, CardNumber = "58921011", Balance = 10, Currency = "ریال", CreatedAt = DateTime.Now, IsDelete = false },
            new Account() { Id = 2, OwnerId =1, CardNumber = "709415", Balance = 45, Currency = "$", CreatedAt = DateTime.Now, IsDelete = false }

        };
    
            _context.Accounts.AddRange(accounts);
            _context.SaveChanges();
            // Act
            var result = _accountController.GetById(1);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Id);
        }

        #endregion

    }

}
    


