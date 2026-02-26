using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NuGet.Common;
using SimpleBank.Areas.User.Controllers;
using SimpleBank.Areas.User.Models;
using SimpleBank.Service.Services.Interface;
using SimpleBank.Service.ViewModel;

namespace SimpleBank.Test;

[TestClass]
public class UserControllerTests
{
    private readonly Mock<IUserService> _userServiceMock;
    private readonly Mock<IAuthService> _authServiceMock;
    private readonly UserController _userController;

    public UserControllerTests()
    {
        _userServiceMock = new Mock<IUserService>();
        _authServiceMock = new Mock<IAuthService>();
        _userController = new UserController(_userServiceMock.Object, _authServiceMock.Object);
    }
    #region Register
    [TestMethod]
    public void RegisterUser_Valid()
    {
        // Arrange
        var model = new UserViewModel
        {
            UserName = "newuser",
            Password = "123"
        };

        _userServiceMock.Setup(s => s.RegisterUser(It.IsAny<SimpleBank.DataLayer.Entities.User.User>())).Returns(true);

        // Act
        var result = _userController.Register(model) as OkObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(200, result.StatusCode);

        _userServiceMock.Verify(s => s.RegisterUser(It.IsAny<SimpleBank.DataLayer.Entities.User.User>()), Times.Once);
    }
    [TestMethod]
    public void RegisterUser_ExistsUser()
    {
        // Arrange
        var model = new UserViewModel
        {
            UserName = "newuser",
            Password = "123"
        };

        _userServiceMock.Setup(s => s.RegisterUser(It.IsAny<SimpleBank.DataLayer.Entities.User.User>())).Returns(false);

        // Act
        var result = _userController.Register(model) as ConflictObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(409, result.StatusCode);

        _userServiceMock.Verify(s => s.RegisterUser(It.IsAny<SimpleBank.DataLayer.Entities.User.User>()), Times.Once);
    }
    [TestMethod]

    public void RegisterUser_InValidUser()
    {
        // Arrange
        var model = new UserViewModel();
        _userController.ModelState.AddModelError("UserName", "Required");

        // Act
        var result = _userController.Register(model) as BadRequestObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.IsInstanceOfType(result, typeof(BadRequestObjectResult));
        Assert.AreEqual(400, result.StatusCode);
        _userServiceMock.Verify(s => s.RegisterUser(It.IsAny<SimpleBank.DataLayer.Entities.User.User>()), Times.Never);
    }

    #endregion
    #region Login
    [TestMethod]
    public void LoginUser_Valid()
    {
        // Arrange
        var model = new UserViewModel { UserName = "Nastaran", Password = "123456" };

        var loginResult = new LoginResultViewModel
        {
            Success = true,
            Token = "fake-jwt-token"
        };

        _authServiceMock.Setup(s => s.Login(model.UserName, model.Password)).Returns(loginResult);
        _userController.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() };

        // Act
        var result = _userController.Login(model) as OkObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(200, result.StatusCode);

        var resultVal = result.Value as LoginResultViewModel;
        Assert.IsNotNull(resultVal);
        Assert.IsTrue(resultVal.Success);
        Assert.AreEqual("fake-jwt-token", resultVal.Token);

        _authServiceMock.Verify(s => s.Login(model.UserName, model.Password), Times.Once);
    }



    [TestMethod]
    public void LoginUser_DoesNotExist_Invalid()
    {
        // Arrange
        var model = new UserViewModel { UserName = "Nastaran", Password = "wrongpass" };

        var loginResult = new LoginResultViewModel { Success = false, Error = "نام کاربری یا رمز عبور اشتباه است", Token = null };

        _authServiceMock.Setup(s => s.Login(model.UserName, model.Password)).Returns(loginResult);

        // Act
        var result = _userController.Login(model) as UnauthorizedObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(401, result.StatusCode);

        var resultVal = result.Value as LoginResultViewModel;
        Assert.IsNotNull(resultVal);
        Assert.IsNull(resultVal.Token);
        Assert.AreEqual("نام کاربری یا رمز عبور اشتباه است", resultVal.Error);

        _authServiceMock.Verify(s => s.Login(model.UserName, model.Password), Times.Once);
    }
    [TestMethod]
    public void LoginUser_Invalid()
    {
        // Arrange
        var model = new UserViewModel { UserName = "Nastaran" };

        _userController.ModelState.AddModelError("Password", "Required");

        // Act
        var result = _userController.Login(model) as BadRequestObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(400, result.StatusCode);

        _authServiceMock.Verify(s => s.Login(model.UserName, model.Password), Times.Never);
    }




    #endregion

}



