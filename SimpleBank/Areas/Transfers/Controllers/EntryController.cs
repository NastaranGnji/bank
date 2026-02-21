using Microsoft.AspNetCore.Mvc;
using SimpleBank.Service.Enums;
using SimpleBank.Service.Services.Interface;
using SimpleBank.Service.ViewModel;
using Swashbuckle.AspNetCore.Annotations;

namespace SimpleBank.Areas.Transfers.Controllers
{
	[Area("Transfers")]
	public class EntryController : Controller
	{
		private readonly IEntryService _entryService;
		private readonly IAccountService _accountService;

		public EntryController(IEntryService entryService, IAccountService accountService)
		{
			_entryService = entryService;
			_accountService = accountService;
		}
		public IActionResult Index()
		{
			return View();
		}


		/// <summary>
		/// ایجاد تراکنش واریز یا برداشت
		/// </summary>
		/// <param name="accountId">آیدی(شناسه) حساب</param>
		/// <param name="amount">مقدار تراکنش</param>
		/// <param name="type">نوع تراکنش (واریز یا برداشت)</param>
		/// <returns>نتیجه عملیات</returns>
		[HttpPost("create")]
		[SwaggerOperation(Summary = "ایجاد تراکنش", Description = "امکان واریز یا برداشت از حساب کاربر")]
		[SwaggerResponse(200, "عملیات موفق", typeof(ActionResultDtoViewModel))]
		[SwaggerResponse(400, "خطا در ورودی")]
		public IActionResult CreateEntry(long accountId, long amount, EntryTypeEnum type)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);

			var result = _entryService.CreateEntryByType(accountId, amount, type);

			if (!result.IsSuccess)
				return BadRequest(result);

			return Ok(result);
		}
	}
}
