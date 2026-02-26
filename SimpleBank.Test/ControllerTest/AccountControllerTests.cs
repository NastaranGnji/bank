using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.TestHost;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using Moq;
using SimpleBank.Areas.User.Controllers;
using SimpleBank.Areas.User.Models;
using SimpleBank.Service.Services.Interface;
using SimpleBank.Service.ViewModel;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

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
        public void ChangeCardNumber_UserValid()
        {
            // Arrange
            var userId = "1";
            var accountId = 10;

            var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, userId)
        };

            var identity = new ClaimsIdentity(claims, "TestAuth");
            var user = new ClaimsPrincipal(identity);

        _accountController.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = user }
            };

            _accountServiceMock
                .Setup(s => s.GetAccountIdByUserId(1))
                .Returns(accountId);

            _accountServiceMock
                .Setup(s => s.ChangeCardNumber(accountId))
                .Returns(new ActionResultDtoViewModel
                {
                    IsSuccess = true,
                    Message = "123456789012"
                });

            // Act
            var result = _accountController.ChangeCardNumber() as OkObjectResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(200, result.StatusCode);

            var data = result.Value as ActionResultDtoViewModel;
            Assert.IsTrue(data.IsSuccess);
        }

        [TestMethod]
        public void ChangeCardNumber_Unauthorized()
        {
            // Arrange
            _accountController.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext() 
            };

            // Act
            var result = _accountController.ChangeCardNumber() as UnauthorizedResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(401, result.StatusCode);
        }

     
    


}


