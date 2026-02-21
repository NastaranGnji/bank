using Microsoft.AspNetCore.Mvc;
using Moq;
using SimpleBank.Areas.Report.Controllers;
using SimpleBank.Areas.User.Controllers;
using SimpleBank.Service.Services.Interface;
using SimpleBank.Service.ViewModel;

namespace SimpleBank.Test;

[TestClass]
public class ReportControllereTest
{
    private readonly Mock<IReportService> _reportServiceMock;
    private readonly ReportController _reportController;

    public ReportControllereTest()
    {
        _reportServiceMock = new Mock<IReportService>();
        _reportController = new ReportController(_reportServiceMock.Object);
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

}
