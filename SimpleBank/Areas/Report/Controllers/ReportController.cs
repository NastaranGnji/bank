using Microsoft.AspNetCore.Mvc;
using SimpleBank.Service.Services.Interface;
using SimpleBank.Service.ViewModel;
using Swashbuckle.AspNetCore.Annotations;

namespace SimpleBank.Areas.Report.Controllers
{
    [Area("Report")]
    public class ReportController : Controller
    {
        private readonly IReportService _reportService;

        public ReportController(IReportService reportService)
        {
            _reportService = reportService;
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
        public IActionResult GetAccountTransactions( long accountId, DateTime? from,DateTime? to)
        {
            var result = _reportService.GetAccountTransactions(accountId, from, to);

            if (result == null || !result.Any())
                return NotFound(new { Message = "تراکنشی یافت نشد یا حساب وجود ندارد" });

            return Ok(result);
        }


    }
}
