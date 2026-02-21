using Microsoft.AspNetCore.Mvc;
using SimpleBank.Service.Services.Interface;
using SimpleBank.Service.ViewModel;
using Swashbuckle.AspNetCore.Annotations;

namespace SimpleBank.Areas.Transfers.Controllers
{
    public class TransferController : Controller
    {
        private readonly ITransferService _transferService;

        public TransferController(ITransferService transferService)
        {
            _transferService = transferService;
        }

        public IActionResult Index()
        {
            return View();
        }


        /// <summary>
        /// ایجاد انتقال وجه
        /// </summary>
        /// <param name="toCardNumber">شماره کارت مقصد</param>
        /// <param name="fromAccountId">آیدی حساب مبدا</param>
        /// <param name="amount">مبلغ</param>
        /// <returns></returns>
        [HttpPost]
        [Route("transfer/create")]

        [SwaggerOperation( Summary = "ایجاد انتقال وجه",  Description = "ثبت انتقال با وضعیت  تاییداولیه" )]
        [SwaggerResponse(200, "عملیات موفق")]
        [SwaggerResponse(400, "خطای ورودی")]
        [SwaggerResponse(404, "حساب یافت نشد")]

        public IActionResult CreateTransfer(string toCardNumber, long fromAccountId,long amount)
        {
            if (string.IsNullOrEmpty(toCardNumber) || amount <= 0)
                return BadRequest(new ActionResultDtoViewModel{ IsSuccess = false, Message = "ورودی نامعتبر است"  });

            var result = _transferService.CreateTransfer(toCardNumber, fromAccountId, amount);

            if (!result.IsSuccess)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }
    }
}
