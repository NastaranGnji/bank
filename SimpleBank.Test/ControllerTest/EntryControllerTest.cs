using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using SimpleBank.Areas.Transfers.Controllers;
using SimpleBank.Areas.User.Controllers;
using SimpleBank.Areas.User.Models;
using SimpleBank.Service.Enums;
using SimpleBank.Service.Services.Interface;
using SimpleBank.Service.ViewModel;
using System.Security.Claims;

namespace SimpleBank.Test;

[TestClass]
public class EntryControllerTest
{
    private readonly Mock<IEntryService> _entryServiceMock;
    private readonly Mock<IAccountService> _accountServiceMock;
    private readonly EntryController _entryController;

    public EntryControllerTest()
    {
        _entryServiceMock = new Mock<IEntryService>();
        _accountServiceMock = new Mock<IAccountService>();
        _entryController = new EntryController(_entryServiceMock.Object, _accountServiceMock.Object);

        var user = new ClaimsPrincipal(new ClaimsIdentity(
            new[] { new Claim(ClaimTypes.NameIdentifier, "1") }
        ));
        _entryController.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = user }
        };
    }

    [TestMethod]
    public void CreateEntry_ValidDeposit()
    {
        long accountId = 1;
        long amount = 100000;
        var type = EntryTypeEnum.Deposit;

        var serviceResult = new ActionResultDtoViewModel { IsSuccess = true, Message = "عملیات با موفقیت انجام شد" };

        _accountServiceMock.Setup(s => s.GetAccountIdByUserId(1)).Returns(accountId);
        _entryServiceMock.Setup(s => s.CreateEntryByType(accountId, amount, type)).Returns(serviceResult);

        var result = _entryController.CreateEntry(amount, type) as OkObjectResult;

        Assert.IsNotNull(result);
        Assert.AreEqual(200, result.StatusCode);

        var resultVal = result.Value as ActionResultDtoViewModel;
        Assert.IsTrue(resultVal.IsSuccess);
        Assert.AreEqual("عملیات با موفقیت انجام شد", resultVal.Message);

        _entryServiceMock.Verify(s => s.CreateEntryByType(accountId, amount, type), Times.Once);
    }

    [TestMethod]
    public void CreateEntry_ValidWithdraw()
    {
        long accountId = 1;
        long amount = 100000;
        var type = EntryTypeEnum.Withdraw;

        var serviceResult = new ActionResultDtoViewModel { IsSuccess = true, Message = "عملیات با موفقیت انجام شد" };

        _accountServiceMock.Setup(s => s.GetAccountIdByUserId(1)).Returns(accountId);
        _entryServiceMock.Setup(s => s.CreateEntryByType(accountId, amount, type)).Returns(serviceResult);

        var result = _entryController.CreateEntry(amount, type) as OkObjectResult;

        Assert.IsNotNull(result);
        Assert.AreEqual(200, result.StatusCode);

        var resultVal = result.Value as ActionResultDtoViewModel;
        Assert.IsTrue(resultVal.IsSuccess);
        Assert.AreEqual("عملیات با موفقیت انجام شد", resultVal.Message);

        _entryServiceMock.Verify(s => s.CreateEntryByType(accountId, amount, type), Times.Once);
    }

    [TestMethod]
    public void CreateEntry_ReturnsBadRequest()
    {
        long accountId = 1;
        long amount = 100000;
        var type = EntryTypeEnum.Withdraw;

        var serviceResult = new ActionResultDtoViewModel { IsSuccess = false, Message = "موجودی کافی نیست"};

        _accountServiceMock.Setup(s => s.GetAccountIdByUserId(1)).Returns(accountId);
        _entryServiceMock.Setup(s => s.CreateEntryByType(accountId, amount, type)).Returns(serviceResult);

        var result = _entryController.CreateEntry(amount, type) as BadRequestObjectResult;

        Assert.IsNotNull(result);
        Assert.AreEqual(400, result.StatusCode);

        var resultVal = result.Value as ActionResultDtoViewModel;
        Assert.IsFalse(resultVal.IsSuccess);
        Assert.AreEqual("موجودی کافی نیست", resultVal.Message);

        _entryServiceMock.Verify(s => s.CreateEntryByType(accountId, amount, type), Times.Once);
    }

    [TestMethod]
    public void CreateEntry_InvalidAmount()
    {
        long accountId = 1;
        long amount = 0;
        var type = EntryTypeEnum.Deposit;

        var serviceResult = new ActionResultDtoViewModel{  IsSuccess = false,  Message = "مقدار وارد شده باید بزرگتر از صفر باشد" };

        _accountServiceMock.Setup(s => s.GetAccountIdByUserId(1)).Returns(accountId);
        _entryServiceMock.Setup(s => s.CreateEntryByType(accountId, amount, type)).Returns(serviceResult);

        var result = _entryController.CreateEntry(amount, type) as BadRequestObjectResult;

        Assert.IsNotNull(result);
        Assert.AreEqual(400, result.StatusCode);

        var resultVal = result.Value as ActionResultDtoViewModel;
        Assert.IsFalse(resultVal.IsSuccess);
        Assert.AreEqual("مقدار وارد شده باید بزرگتر از صفر باشد", resultVal.Message);

        _entryServiceMock.Verify(s => s.CreateEntryByType(accountId, amount, type), Times.Once);
    }

    [TestMethod]
    public void CreateEntry_InvalidType_ReturnsBadRequest()
    {
        long accountId = 1;
        long amount = 100;
        var type = (EntryTypeEnum)999;

        var serviceResult = new ActionResultDtoViewModel {  IsSuccess = false, Message = "نوع برداشت یا واریز را انتخاب کنید" };

        _accountServiceMock.Setup(s => s.GetAccountIdByUserId(1)).Returns(accountId);
        _entryServiceMock.Setup(s => s.CreateEntryByType(accountId, amount, type)).Returns(serviceResult);

        var result = _entryController.CreateEntry(amount, type) as BadRequestObjectResult;

        Assert.IsNotNull(result);
        Assert.AreEqual(400, result.StatusCode);

        var resultVal = result.Value as ActionResultDtoViewModel;
        Assert.IsFalse(resultVal.IsSuccess);
        Assert.AreEqual("نوع برداشت یا واریز را انتخاب کنید", resultVal.Message);

        _entryServiceMock.Verify(s => s.CreateEntryByType(accountId, amount, type), Times.Once);
    }

    [TestMethod]
    public void CreateEntry_NullAccountId_UsesUserAccount()
    {
        long userAccountId = 5;
        long amount = 1000;
        var type = EntryTypeEnum.Deposit;

        var serviceResult = new ActionResultDtoViewModel {   IsSuccess = true,  Message = "عملیات با موفقیت انجام شد" };

        _accountServiceMock.Setup(s => s.GetAccountIdByUserId(1)).Returns(userAccountId);
        _entryServiceMock.Setup(s => s.CreateEntryByType(userAccountId, amount, type)).Returns(serviceResult);

        var result = _entryController.CreateEntry(amount, type) as OkObjectResult;

        Assert.IsNotNull(result);
        Assert.AreEqual(200, result.StatusCode);

        var resultVal = result.Value as ActionResultDtoViewModel;
        Assert.IsTrue(resultVal.IsSuccess);
        Assert.AreEqual("عملیات با موفقیت انجام شد", resultVal.Message);

        _accountServiceMock.Verify(s => s.GetAccountIdByUserId(1), Times.Once);
        _entryServiceMock.Verify(s => s.CreateEntryByType(userAccountId, amount, type), Times.Once);
    }
}

