using Microsoft.AspNetCore.Mvc;
using SimpleBank.Areas.User.Models;
using SimpleBank.Service.Services.Interface;
using SimpleBank.Service.ViewModel;
using SimpleBank.DataLayer.Entities.User;
using Swashbuckle.AspNetCore.Annotations;

namespace SimpleBank.Areas.User.Controllers
{
	[Area("user")]
	public class UserController : Controller
	{
		private readonly IUserService _userService;
		private readonly IAuthService _authService;

		public UserController(IUserService userService, IAuthService authService)
		{
			_userService = userService;
			_authService = authService;
		}
		public IActionResult Index()
		{
			return View();
		}
		#region login
		/// <summary>
		/// ورود کاربر به سیستم
		/// </summary>
		/// <param name="model">نام کاربری و رمز عبور</param>
		/// <returns>نتیجه ورود و توکن در صورت موفقیت</returns>
		[HttpPost("login")]
		[SwaggerOperation(Summary = "ورود کاربر", Description = "ورود کاربر و دریافت توکن JWT")]
		[SwaggerResponse(200, "ورود موفق", typeof(LoginResultViewModel))]
		[SwaggerResponse(400, "خطا در ورودی")]
		[SwaggerResponse(401, "نام کاربری یا رمز عبور اشتباه است")]
		public IActionResult Login( UserViewModel model)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);

			var result = _authService.Login(model.UserName, model.Password);

			if (!result.Success)
				return Unauthorized(result);

			return Ok(result);
		}
		#endregion
		#region Register
		[HttpPost("register")]
		[SwaggerOperation(Summary = "ثبت نام کاربر", Description = "ثبت نام موفق و ایجاد حساب برای کاربر در سیستم")]
		[SwaggerResponse(200, "ثبت موفق")]
		[SwaggerResponse(400, "خطا در ورودی")]
		public IActionResult Register(UserViewModel model)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);

			var result = _userService.RegisterUser(new SimpleBank.DataLayer.Entities.User.User
			{
				UserName = model.UserName,
				Password = model.Password
			});

			if (!result)
				return Conflict(new { Message = "این نام کاربری قبلا ثبت شده است" });

			return Ok(new { Message = "ثبت‌نام موفق" });
		}
		#endregion
	}
}
