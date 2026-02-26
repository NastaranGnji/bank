using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NuGet.Common;
using SimpleBank.Areas.User.Models;
using SimpleBank.DataLayer.Entities.User;
using SimpleBank.Service.Services.Interface;
using SimpleBank.Service.ViewModel;
using Swashbuckle.AspNetCore.Annotations;
using System.Security.Claims;

namespace SimpleBank.Areas.User.Controllers
{
    [Area("User")]
    [Route("User/[controller]")]
    public class UserController : Controller
	{
		private readonly IUserService _userService;
		private readonly IAuthService _authService;

		public UserController(IUserService userService, IAuthService authService)
		{
			_userService = userService;
			_authService = authService;
		}
        [HttpGet]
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
        [AllowAnonymous]
        [HttpPost("login")]
        [SwaggerOperation(Summary = "ورود کاربر", Description = "ورود کاربر و دریافت توکن JWT")]
        [SwaggerResponse(200, "ورود موفق", typeof(LoginResultViewModel))]
        [SwaggerResponse(400, "خطا در ورودی")]
        [SwaggerResponse(401, "نام کاربری یا رمز عبور اشتباه است")]
        public IActionResult Login( UserViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

           
            var loginResult = _authService.Login(model.UserName, model.Password);

            if (!loginResult.Success)
                return Unauthorized(loginResult);

            Response.Cookies.Append("JWT", loginResult.Token, new CookieOptions
            {
                HttpOnly = true,
                Secure = false, // برای لوکال
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddMinutes(30)
            });

            return Ok(loginResult);
        }

        #endregion
        #region Register
        [AllowAnonymous]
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
