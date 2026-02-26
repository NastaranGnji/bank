using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SimpleBank.Extensions;
using SimpleBank.Service.Services.Interface;
using SimpleBank.Service.ViewModel;
using Swashbuckle.AspNetCore.Annotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace SimpleBank.Areas.User.Controllers
{
	[Area("user")]
    [Authorize]
    public class AccountController : Controller
	{
	
		private readonly IAccountService _accountService;
		private readonly IUserService _userService;

		public AccountController(IAccountService accountService, IUserService userService)
		{
			_accountService = accountService;
			_userService = userService;
		}

		public IActionResult Index()
		{
			return View();
		}

        /// <summary>
        /// تغییر شماره کارت حساب کاربری
        /// </summary>
        /// <param name="accountId">شناسه حساب</param>
        /// <returns>شماره کارت جدید یا پیام خطا</returns>
        [HttpPost("ChangeCardNumber")]
        [SwaggerOperation(Summary = "تغییر شماره کارت", Description = "ایجاد شماره کارت جدید برای حساب و بازگرداندن آن به کاربر")]
		[SwaggerResponse(200, "شماره کارت تغییر یافت و شماره جدید بازگشت داده شد")]
		[SwaggerResponse(404, "حساب یافت نشد")]
        [Authorize]
        public IActionResult ChangeCardNumber(long ?accountId)
        {
            var userId = User.GetUserId();
            if (userId == null) return Unauthorized();
            if (accountId == null || accountId == 0)
            {
                accountId = _accountService.GetAccountIdByUserId(userId.Value) ?? 0;
                if (accountId == null)
                    return NotFound("اکانت پیدا نشد");
            }
            var result = _accountService.ChangeCardNumber(accountId ?? 0);

			if (!result.IsSuccess)
				return NotFound(new ActionResultDtoViewModel() { IsSuccess = result.IsSuccess, Message = result.Message });

			return Ok(new ActionResultDtoViewModel() { IsSuccess = result.IsSuccess, Message = result.Message });
		}


	}
}
