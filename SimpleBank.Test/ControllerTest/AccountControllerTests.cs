using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using SimpleBank.Areas.User.Controllers;
using SimpleBank.Areas.User.Models;
using SimpleBank.Service.Services.Interface;
using SimpleBank.Service.ViewModel;
using System.Security.Claims;

namespace SimpleBank.Test;

[TestClass]
public class AccountControllerTests
{
    private readonly Mock<IUserService> _userServiceMock;
    private readonly Mock<IAccountService> _accountServiceMock;
    private readonly AccountController _accountController;

    public AccountControllerTests()
    {
        _userServiceMock = new Mock<IUserService>();
        _accountServiceMock = new Mock<IAccountService>();
        _accountController = new AccountController(_accountServiceMock.Object, _userServiceMock.Object);

        // Mock User
        var user = new ClaimsPrincipal(new ClaimsIdentity(
            new[] { new Claim(ClaimTypes.NameIdentifier, "1") }
        ));
        _accountController.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = user }
        };
    }

    [TestMethod]
    public void ChangeCardNumber_Valid()
    {
        // Arrange
        long userAccountId = 1;

        var ReturnModel = new ActionResultDtoViewModel
        {
            IsSuccess = true,
            Message = "183075302306"
        };

        _accountServiceMock.Setup(s => s.GetAccountIdByUserId(1)).Returns(userAccountId);
        _accountServiceMock.Setup(s => s.ChangeCardNumber(userAccountId)).Returns(ReturnModel);

        // Act
        var result = _accountController.ChangeCardNumber() as OkObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(200, result.StatusCode);

        var resultVal = result.Value as ActionResultDtoViewModel;
        Assert.IsNotNull(resultVal);
        Assert.IsTrue(resultVal.IsSuccess);
        Assert.AreEqual(12, resultVal.Message.Length);

        _accountServiceMock.Verify(s => s.GetAccountIdByUserId(1), Times.Once);
        _accountServiceMock.Verify(s => s.ChangeCardNumber(userAccountId), Times.Once);
    }

    [TestMethod]
    public void ChangeCardNumber_InValid()
    {
        // Arrange
        long userAccountId = 120;

        var ReturnModel = new ActionResultDtoViewModel{  IsSuccess = false, Message = "حساب کاربری یافت نشد."   };

        _accountServiceMock.Setup(s => s.GetAccountIdByUserId(1)).Returns(userAccountId);
        _accountServiceMock.Setup(s => s.ChangeCardNumber(userAccountId)).Returns(ReturnModel);

        // Act
        var result = _accountController.ChangeCardNumber() as NotFoundObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(404, result.StatusCode);

        var resultVal = result.Value as ActionResultDtoViewModel;
        Assert.IsNotNull(resultVal);
        Assert.IsFalse(resultVal.IsSuccess);
        Assert.AreEqual("حساب کاربری یافت نشد.", resultVal.Message);

        _accountServiceMock.Verify(s => s.GetAccountIdByUserId(1), Times.Once);
        _accountServiceMock.Verify(s => s.ChangeCardNumber(userAccountId), Times.Once);
    }

    [TestMethod]
    public void ChangeCardNumber_NullAccount_UsesUserAccount()
    {
        // Arrange
        long userAccountId = 5;

        var serviceResult = new ActionResultDtoViewModel { IsSuccess = true,Message = "شماره کارت تغییر یافت"};

        _accountServiceMock.Setup(s => s.GetAccountIdByUserId(1)).Returns(userAccountId);
        _accountServiceMock.Setup(s => s.ChangeCardNumber(userAccountId)).Returns(serviceResult);

        // Act
        var result = _accountController.ChangeCardNumber() as OkObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(200, result.StatusCode);

        var value = result.Value as ActionResultDtoViewModel;
        Assert.IsTrue(value.IsSuccess);
        Assert.AreEqual("شماره کارت تغییر یافت", value.Message);

        _accountServiceMock.Verify(s => s.GetAccountIdByUserId(1), Times.Once);
        _accountServiceMock.Verify(s => s.ChangeCardNumber(userAccountId), Times.Once);
    }

    [TestMethod]
    public void ChangeCardNumber_Unauthorized_ReturnsUnauthorized()
    {
        // Arrange
        _accountController.ControllerContext.HttpContext.User = new ClaimsPrincipal();

        // Act
        var result = _accountController.ChangeCardNumber() as UnauthorizedResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(401, result.StatusCode);
    }
}

