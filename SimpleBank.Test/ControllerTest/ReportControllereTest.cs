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
        _reportController = new ReportController(_reportServiceMock.Object, _accountServiceMock.Object);
        var user = new ClaimsPrincipal(new ClaimsIdentity(
    new[] { new Claim(ClaimTypes.NameIdentifier, "1") }
));
        _reportController.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = user }
        };
    }
    [TestMethod]
    public void GetAccountReport_Valid()
    {
        // Arrange
        long accountId = 1;

        var mockData = new List<ReportViewModel> { new ReportViewModel { CardNumber = "123456789012", Amount = 1000, TransactionType = "واریز",   TransactionDate = DateTime.Now } };

        _reportServiceMock.Setup(s => s.GetAccountTransactions(accountId, null, null)) .Returns(mockData);

        // Act
        var result = _reportController.GetAccountTransactions(accountId, null, null) as OkObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(200, result.StatusCode);

        var data = result.Value as List<ReportViewModel>;
        Assert.IsNotNull(data);
        Assert.AreEqual(1, data.Count);

        _reportServiceMock.Verify(s => s.GetAccountTransactions(accountId, null, null), Times.Once);
    }
    [TestMethod]
    public void GetAccount_Invalid()
    {
        // Arrange
        long accountId = 1;

        _reportServiceMock.Setup(s => s.GetAccountTransactions(accountId, null, null)).Returns(new List<ReportViewModel>());

        // Act
        var result = _reportController.GetAccountTransactions(accountId, null, null) as NotFoundObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(404, result.StatusCode);

        _reportServiceMock.Verify(s => s.GetAccountTransactions(accountId, null, null), Times.Once);
    }
    [TestMethod]
    public void GetAccountTransactions_NullAccount_ReturnsOk()
    {
        // Arrange
        long? accountId = null;
        long userAccountId = 5;
        DateTime? from = new DateTime(2026, 1, 1);
        DateTime? to = new DateTime(2026, 2, 1);
        var transactions = new List<ReportViewModel>
        {
            new ReportViewModel { Id = 1, Amount = 1000, TransactionDate = DateTime.Now }
        };

        _accountServiceMock.Setup(s => s.GetAccountIdByUserId(1)).Returns(userAccountId);
        _reportServiceMock.Setup(s => s.GetAccountTransactions(userAccountId, from, to))
            .Returns(transactions);

        // Act
        var result = _reportController.GetAccountTransactions(accountId, from, to) as OkObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(200, result.StatusCode);

        var value = result.Value as List<ReportViewModel>;
        Assert.IsNotNull(value);
        Assert.AreEqual(1, value.Count);

        _accountServiceMock.Verify(s => s.GetAccountIdByUserId(1), Times.Once);
        _reportServiceMock.Verify(s => s.GetAccountTransactions(userAccountId, from, to), Times.Once);
    }

}
