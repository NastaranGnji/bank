using Microsoft.AspNetCore.Mvc;
using Moq;
using SimpleBank.Areas.User.Controllers;
using SimpleBank.Areas.User.Models;
using SimpleBank.Service.Services.Interface;
using SimpleBank.Service.ViewModel;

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
		_accountController = new AccountController( _accountServiceMock.Object, _userServiceMock.Object);
	}
	[TestMethod]
	public void ChangeCardNumber_Valid()
	{
		// Arrange
		long accountId = 1;
		var ReturnModel = new ActionResultDtoViewModel
		{
			IsSuccess = true,
			Message = "183075302306"
		};

		_accountServiceMock.Setup(s => s.ChangeCardNumber(accountId)).Returns(ReturnModel);

		// Act
		var result = _accountController.ChangeCardNumber(accountId) as OkObjectResult;

		// Assert
		Assert.IsNotNull(result);
		Assert.AreEqual(200, result.StatusCode);

		var resultVal = result.Value as ActionResultDtoViewModel;
		Assert.IsNotNull(resultVal);
		Assert.IsTrue(resultVal.IsSuccess);
		Assert.AreEqual(12, resultVal.Message.Length); 

		_accountServiceMock.Verify(s => s.ChangeCardNumber(accountId), Times.Once);
	}
	[TestMethod]
	public void ChangeCardNumber_InValid()
	{
		// Arrange
		long accountId = 120;
		var ReturnModel = new ActionResultDtoViewModel
		{
			IsSuccess = false,
			Message = "حساب کاربری یافت نشد."
		};

		_accountServiceMock.Setup(s => s.ChangeCardNumber(accountId)).Returns(ReturnModel);

		// Act
		var result = _accountController.ChangeCardNumber(accountId) as NotFoundObjectResult;

		// Assert
		Assert.IsNotNull(result);
		Assert.AreEqual(404, result.StatusCode);

		var resultVal = result.Value as ActionResultDtoViewModel;
		Assert.IsNotNull(resultVal);
		Assert.IsFalse(resultVal.IsSuccess);
		Assert.AreEqual("حساب کاربری یافت نشد.", resultVal.Message);

		_accountServiceMock.Verify(s => s.ChangeCardNumber(accountId), Times.Once);
	}

}
