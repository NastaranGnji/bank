using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SimpleBank.Extensions;
using SimpleBank.Service.Services.Interface;
using SimpleBank.Service.ViewModel;
using Swashbuckle.AspNetCore.Annotations;

namespace SimpleBank.Areas.Report.Controllers
{
    [Area("Report")]
    [Authorize]
    public class ReportController : Controller
    {
        private readonly IReportService _reportService;

        private readonly IAccountService _accountService;

        public ReportController(IReportService reportService, IAccountService accountService)
        {
            _reportService = reportService;

            _accountService = accountService;
        }
        public IActionResult Index()
        {
            return View();
        }


        /// <summary>
        /// دریافت گزارش تراکنش‌های حساب
        /// </summary>
        /// <param name="accountId">شناسه حساب</param>
        /// <param name="from">تاریخ شروع (اختیاری)</param>
        /// <param name="to">تاریخ پایان (اختیاری)</param>
        /// <returns>لیست تراکنش‌ها</returns>
        [HttpGet("transactions")]
        [SwaggerOperation(Summary = "گزارش تراکنش‌ها", Description = "نمایش واریز، برداشت و انتقالات یک حساب")]
        [SwaggerResponse(200, "لیست تراکنش‌ها", typeof(List<ReportViewModel>))]
        [SwaggerResponse(404, "حساب یافت نشد")]
        [Authorize]
        public IActionResult GetAccountTransactions( long? accountId, DateTime? from,DateTime? to)
        {
            var userId = User.GetUserId();
            if (userId == null) return Unauthorized();
            if (accountId == null || accountId == 0)
            {
                accountId = _accountService.GetAccountIdByUserId(userId.Value) ?? 0;
                if (accountId == null)
                    return NotFound("اکانت پیدا نشد");
            }

            var result = _reportService.GetAccountTransactions(accountId??0, from, to);

            if (result == null || !result.Any())
                return NotFound(new { Message = "تراکنشی یافت نشد یا حساب وجود ندارد" });

            return Ok(result);
        }


    }
}
