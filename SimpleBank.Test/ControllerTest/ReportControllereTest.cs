using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using SimpleBank.Areas.Report.Controllers;
using SimpleBank.Areas.Transfers.Controllers;
using SimpleBank.Areas.User.Controllers;
using SimpleBank.Service.Services.Interface;
using SimpleBank.Service.ViewModel;
using System.Security.Claims;

namespace SimpleBank.Test;

[TestClass]
public class ReportControllereTest
{
    private readonly Mock<IReportService> _reportServiceMock;
    private readonly Mock<IAccountService> _accountServiceMock;
    private readonly ReportController _reportController;

    public ReportControllereTest()
    {
        _reportServiceMock = new Mock<IReportService>();
        _accountServiceMock = new Mock<IAccountService>();

        _reportController = new ReportController(
            _reportServiceMock.Object,
            _accountServiceMock.Object
        );

        var user = new ClaimsPrincipal(new ClaimsIdentity(
            new[] { new Claim(ClaimTypes.NameIdentifier, "1") }
        ));

        _reportController.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = user }
        };
    }

    [TestMethod]
    public void GetAccountTransactions_Valid()
    {
        // Arrange
        long accountId = 1;

        var mockData = new List<ReportViewModel>
        { new ReportViewModel  { CardNumber = "123456789012", Amount = 1000, TransactionType = "واریز",TransactionDate = DateTime.Now   }  };

        _accountServiceMock.Setup(s => s.GetAccountIdByUserId(1)).Returns(accountId);

        _reportServiceMock.Setup(s => s.GetAccountTransactions(accountId, null, null)).Returns(mockData);

        // Act
        var result = _reportController.GetAccountTransactions(null, null) as OkObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(200, result.StatusCode);

        var data = result.Value as List<ReportViewModel>;
        Assert.IsNotNull(data);
        Assert.AreEqual(1, data.Count);

        _accountServiceMock.Verify(s => s.GetAccountIdByUserId(1), Times.Once);
        _reportServiceMock.Verify(s => s.GetAccountTransactions(accountId, null, null), Times.Once);
    }

    [TestMethod]
    public void GetAccountTransactions_AccountNotFound()
    {
        // Arrange
        _accountServiceMock.Setup(s => s.GetAccountIdByUserId(1)).Returns((long?)null);

        // Act
        var result = _reportController.GetAccountTransactions(null, null) as NotFoundObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(404, result.StatusCode);

        _accountServiceMock.Verify(s => s.GetAccountIdByUserId(1), Times.Once);
    }

    [TestMethod]
    public void GetAccountTransactions_NoTransactions()
    {
        // Arrange
        long accountId = 2;

        _accountServiceMock.Setup(s => s.GetAccountIdByUserId(1)).Returns(accountId);

        _reportServiceMock.Setup(s => s.GetAccountTransactions(accountId, null, null)).Returns(new List<ReportViewModel>());

        // Act
        var result = _reportController.GetAccountTransactions(null, null) as NotFoundObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(404, result.StatusCode);

        _accountServiceMock.Verify(s => s.GetAccountIdByUserId(1), Times.Once);
        _reportServiceMock.Verify(s => s.GetAccountTransactions(accountId, null, null), Times.Once);
    }

    [TestMethod]
    public void GetAccountTransactions_UserUnauthorized()
    {
        // Arrange
        var controller = new ReportController(
            _reportServiceMock.Object,
            _accountServiceMock.Object
        );

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext() 
        };

        // Act
        var result = controller.GetAccountTransactions(null, null);

        // Assert
        Assert.IsInstanceOfType(result, typeof(UnauthorizedResult));
    }
}

