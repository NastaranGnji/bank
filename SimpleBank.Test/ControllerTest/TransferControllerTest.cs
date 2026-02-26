using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using SimpleBank.Areas.Report.Controllers;
using SimpleBank.Areas.Transfers.Controllers;
using SimpleBank.Service.Enums;
using SimpleBank.Service.Services.Interface;
using SimpleBank.Service.ViewModel;
using System.Security.Claims;

namespace SimpleBank.Test;

[TestClass]
public class TransferControllerTest
{
    private readonly Mock<ITransferService> _transferServiceMock;
    private readonly Mock<IAccountService> _accountServiceMock;
    private readonly TransferController _transferController;

    public TransferControllerTest()
    {
        _transferServiceMock = new Mock<ITransferService>();
        _accountServiceMock = new Mock<IAccountService>();

        _transferController = new TransferController(
            _transferServiceMock.Object,
            _accountServiceMock.Object
        );

        var user = new ClaimsPrincipal(new ClaimsIdentity(
            new[] { new Claim(ClaimTypes.NameIdentifier, "1") }
        ));

        _transferController.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = user }
        };
    }

    [TestMethod]
    public void CreateInitialTransfer_Valid()
    {
        // Arrange
        string toCard = "123456789012";
        long fromAccountId = 1;
        long amount = 500000;

        _accountServiceMock.Setup(s => s.GetAccountIdByUserId(1)).Returns(fromAccountId);

        _transferServiceMock.Setup(s => s.CreateTransfer(toCard, fromAccountId, amount))
            .Returns(new ActionResultDtoViewModel{ IsSuccess = true, Message = "انتقال ثبت شد"  });

        // Act
        var result = _transferController.CreateTransfer(toCard, amount) as OkObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(200, result.StatusCode);

        var value = result.Value as ActionResultDtoViewModel;
        Assert.IsTrue(value.IsSuccess);
        Assert.AreEqual("انتقال ثبت شد", value.Message);

        _accountServiceMock.Verify(s => s.GetAccountIdByUserId(1), Times.Once);
        _transferServiceMock.Verify(s => s.CreateTransfer(toCard, fromAccountId, amount), Times.Once);
    }

    [TestMethod]
    public void CreateInitialTransfer_BadRequest()
    {
        // Arrange
        string toCard = null;
        long amount = 0;

        _accountServiceMock.Setup(s => s.GetAccountIdByUserId(1)).Returns(1);

        // Act
        var result = _transferController.CreateTransfer(toCard, amount) as BadRequestObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(400, result.StatusCode);

        var value = result.Value as ActionResultDtoViewModel;
        Assert.IsFalse(value.IsSuccess);
        Assert.AreEqual("ورودی نامعتبر است", value.Message);

        _transferServiceMock.Verify(
            s => s.CreateTransfer(It.IsAny<string>(), It.IsAny<long>(), It.IsAny<long>()),
            Times.Never
        );
    }

    [TestMethod]
    public void CreateInitialTransfer_Invalid()
    {
        // Arrange
        string toCard = "123456789012";
        long fromAccountId = 1;
        long amount = 500000;

        _accountServiceMock.Setup(s => s.GetAccountIdByUserId(1)).Returns(fromAccountId);

        _transferServiceMock.Setup(s => s.CreateTransfer(toCard, fromAccountId, amount)).Returns(new ActionResultDtoViewModel {IsSuccess = false, Message = "موجودی کافی نیست"    });

        // Act
        var result = _transferController.CreateTransfer(toCard, amount) as BadRequestObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(400, result.StatusCode);

        var value = result.Value as ActionResultDtoViewModel;
        Assert.IsFalse(value.IsSuccess);
        Assert.AreEqual("موجودی کافی نیست", value.Message);

        _transferServiceMock.Verify(s => s.CreateTransfer(toCard, fromAccountId, amount), Times.Once);
    }

    [TestMethod]
    public void CreateTransfer_NullFromAccount_UsesUserAccount()
    {
        // Arrange
        long? userAccountId = 5;
        string toCard = "123456789012";
        long amount = 500000;

        _accountServiceMock.Setup(s => s.GetAccountIdByUserId(1)).Returns(userAccountId);

        var serviceResult = new ActionResultDtoViewModel {  IsSuccess = true,    Message = "انتقال ثبت شد" };

        _transferServiceMock.Setup(s => s.CreateTransfer(toCard, userAccountId.Value, amount)).Returns(serviceResult);

        // Act
        var result = _transferController.CreateTransfer(toCard, amount) as OkObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(200, result.StatusCode);

        var value = result.Value as ActionResultDtoViewModel;
        Assert.IsTrue(value.IsSuccess);
        Assert.AreEqual("انتقال ثبت شد", value.Message);

        _accountServiceMock.Verify(s => s.GetAccountIdByUserId(1), Times.Once);
        _transferServiceMock.Verify(s => s.CreateTransfer(toCard, userAccountId.Value, amount), Times.Once);
    }
}

