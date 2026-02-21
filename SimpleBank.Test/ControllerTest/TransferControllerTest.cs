using Microsoft.AspNetCore.Mvc;
using Moq;
using SimpleBank.Areas.Report.Controllers;
using SimpleBank.Areas.Transfers.Controllers;
using SimpleBank.Service.Services.Interface;
using SimpleBank.Service.ViewModel;

namespace SimpleBank.Test;

[TestClass]
public class TransferControllerTest
{
    private readonly Mock<ITransferService> _transferServiceMock;
    private readonly TransferController _transferController;

    public TransferControllerTest()
    {
        _transferServiceMock = new Mock<ITransferService>();
        _transferController = new TransferController(_transferServiceMock.Object);
    }
    [TestMethod]
    public void CreateInitialTransfer_Valid()
    {
        // Arrange
        string toCard = "123456789012";
        long fromAccountId = 1;
        long amount = 500000;
        _transferServiceMock.Setup(s => s.CreateTransfer(toCard, fromAccountId, amount)).Returns(new ActionResultDtoViewModel { IsSuccess = true, Message = "انتقال ثبت شد" });

        // Act
        var result = _transferController.CreateTransfer(toCard, fromAccountId, amount) as OkObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(200, result.StatusCode);

        var value = result.Value as ActionResultDtoViewModel;
        Assert.IsTrue(value.IsSuccess);
        Assert.AreEqual("انتقال ثبت شد", value.Message);

        _transferServiceMock.Verify(s => s.CreateTransfer(toCard, fromAccountId, amount), Times.Once);
    }
    [TestMethod]
    public void CreateInitialTransfer_BadRequest()
    {
        // Arrange
        string toCard = null;
        long fromAccountId = 1;
        long amount = 0;

        // Act
        var result = _transferController.CreateTransfer(toCard, fromAccountId, amount) as BadRequestObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(400, result.StatusCode);

        var value = result.Value as ActionResultDtoViewModel;
        Assert.IsFalse(value.IsSuccess);
        Assert.AreEqual("ورودی نامعتبر است", value.Message); 
        _transferServiceMock.Verify(s => s.CreateTransfer(It.IsAny<string>(), It.IsAny<long>(), It.IsAny<long>()), Times.Never);
         }
        [TestMethod]
        public void CreateInitialTransfer_Invalid()
        {
            // Arrange
            string toCard = "123456789012";
            long fromAccountId = 1;
            long amount = 500000;
            _transferServiceMock.Setup(s => s.CreateTransfer(toCard, fromAccountId, amount)).Returns(new ActionResultDtoViewModel { IsSuccess = false, Message = "موجودی کافی نیست" });

            // Act
            var result = _transferController.CreateTransfer(toCard, fromAccountId, amount) as BadRequestObjectResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(400, result.StatusCode);

            var value = result.Value as ActionResultDtoViewModel;
            Assert.IsFalse(value.IsSuccess);
            Assert.AreEqual("موجودی کافی نیست", value.Message);

            _transferServiceMock.Verify(s => s.CreateTransfer(toCard, fromAccountId, amount), Times.Once);
        }
    
}
