using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using SimpleBank.Areas.Transfers.Controllers;
using SimpleBank.Areas.User;
using SimpleBank.DataLayer.Context;
using SimpleBank.DataLayer.Entities;
using SimpleBank.DataLayer.Entities.User;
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
    public class TransferTest
    {
        #region Constractor
        private TransferService _transferService;
        private Mock<ITransferService> _mockTransferService;
        private TransfersController _transferControllerMock;
        private TransfersController _transferController;
        private SimpleBankContext _context;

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
            _transferService = new TransferService(_context);
            _mockTransferService = new Mock<ITransferService>();
            _transferControllerMock = new TransfersController(_mockTransferService.Object);
            _transferController = new TransfersController(_transferService);

        }
        #endregion
        [TestMethod]
        public void Create_ValidTransfer_Test()
        {
            _context.Users.AddRange(
                new User { Id = 1, UserName = "existingUser1", Password = "123", CreatedAt = DateTime.Now, ModifiedDate = DateTime.Now, IsDelete = false },
                new User { Id = 2, UserName = "existingUser2", Password = "123", CreatedAt = DateTime.Now, ModifiedDate = DateTime.Now, IsDelete = false }
            );
            var accounts = new List<Account>
    {
         new Account() { Id = 1, OwnerId = 2, CardNumber = "58921011", Balance = 3000, Currency = "ریال", CreatedAt = DateTime.Now, IsDelete = false },
            new Account() { Id = 2, OwnerId =1, CardNumber = "709415", Balance = 2000, Currency = "ریال", CreatedAt = DateTime.Now, IsDelete = false }

        };

            _context.Accounts.AddRange(accounts);
            _context.SaveChanges();


            // Arrange
            var transfer = new Transfer
            {
                FromAccountId = 1,
                ToAccountId = 2,
                Amount = 500
            };

           
         
            // Act
            var result = _transferController.Create(transfer) as OkObjectResult;
            //var result = _transferController.Create(transfer) as BadRequestObjectResult;// نامعتبر

            // Assert


            // نامعتبر
            //Assert.IsNotNull(result);
            //Assert.AreEqual(400, result.StatusCode);
            //Assert.AreEqual("اطلاعات نامعتبر است.", result.Value);

            Assert.IsNotNull(result);
            Assert.AreEqual(200, result.StatusCode);
            var from = _context.Accounts.Find(transfer.FromAccountId);
            var to = _context.Accounts.Find(transfer.ToAccountId);
            var entries = _context.Entries.ToList();
            var returnedTransfer = result.Value as Transfer;
            Assert.IsNotNull(returnedTransfer);
            Assert.AreEqual(1, returnedTransfer.Id);
            Assert.AreEqual(500, returnedTransfer.Amount);
        }

        [TestMethod]
  
        public void GetById_Test()
        {
            // Arrange
            var transferId = 1;
            var transfer = new Transfer
            {
                Id = transferId,
                FromAccountId = 1,
                ToAccountId = 2,
                Amount = 500,
                CreatedAt = DateTime.Now
            };
            _context.Transfers.Add(transfer);
            _context.SaveChanges();
            //_mockTransferService
            //    .Setup(s => s.GetById(transferId))
            //    .Returns(transfer);

            // Act
            var result = _transferController.GetById(transferId) as OkObjectResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(200, result.StatusCode);

            var returnedTransfer = result.Value as Transfer;
            Assert.IsNotNull(returnedTransfer);
            Assert.AreEqual(transferId, returnedTransfer.Id);
            Assert.AreEqual(500, returnedTransfer.Amount);
        }
        [TestMethod]
        public void GetById_NonExistingTransfer_ShouldReturnNotFound()
        {
            // Arrange
            var transferId = 100; // فرضاً وجود ندارد

            _mockTransferService
                .Setup(s => s.GetById(transferId))
                .Returns((Transfer)null);

            // Act
            var result = _transferController.GetById(transferId);

            // Assert
            Assert.IsInstanceOfType(result, typeof(NotFoundResult));
        }

    }
}
    

