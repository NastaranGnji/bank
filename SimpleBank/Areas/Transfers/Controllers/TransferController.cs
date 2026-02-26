using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using SimpleBank.Extensions;
using SimpleBank.Service.Services.Interface;
using SimpleBank.Service.ViewModel;
using Swashbuckle.AspNetCore.Annotations;

namespace SimpleBank.Areas.Transfers.Controllers
{
    [Area("Transfers")]
    [Authorize]
    public class TransferController : Controller
    {
        private readonly ITransferService _transferService;
        private readonly IAccountService _accountService;

        public TransferController(ITransferService transferService, IAccountService accountService)
        {
            _transferService = transferService;
            _accountService = accountService;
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

        public IActionResult CreateTransfer(string toCardNumber, long? fromAccountId,long amount)
        {
            var userId = User.GetUserId();
            if (userId == null) return Unauthorized();
            if (fromAccountId == null || fromAccountId == 0)
            {
                fromAccountId = _accountService.GetAccountIdByUserId(userId.Value) ?? 0;
                if (fromAccountId == null)
                    return NotFound("اکانت پیدا نشد");
            }
            if (string.IsNullOrEmpty(toCardNumber) || amount <= 0)
                return BadRequest(new ActionResultDtoViewModel{ IsSuccess = false, Message = "ورودی نامعتبر است"  });

            var result = _transferService.CreateTransfer(toCardNumber, fromAccountId??0, amount);

            if (!result.IsSuccess)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }
    }
}
