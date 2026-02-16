using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.DotNet.Scaffolding.Shared.Messaging;
using SimpleBank.DataLayer.Entities.User;
using SimpleBank.Service.Services.Interface;
using SimpleBank.Service.ViewModel;
using System.Net;

namespace SimpleBank.Areas.User.Controllers
{
    [Area("User")]
    public class UserController : Controller
    {
        private IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult GetCustomer()
        {
            var result = new ObjectResult(_userService.GetAll())
            {
                //مثلا میگیم استتوسش اوکی بشه 
                //با کد های مختلف استتوس وضعیت خای مختلف میشه در نظرگرفت
                StatusCode = (int)HttpStatusCode.OK
            };
            //هر مقداری که قراره به هدر ادد بشه رو اینجا اضافه میکنیم
            //Request.HttpContext.Response.Headers.Add("X-Count", us.CountCustomer().ToString());
            Request.HttpContext.Response.Headers.Add("X-Name", "Eglantine");

            return result;
        }
        [HttpPost]
        public IActionResult CreateUser(SimpleBank.DataLayer.Entities.User.User user)
        {
            //if (!ModelState.IsValid)
            //{
            //    //(customer) اگر صفت های مدلم
            //    //یا همون پراپرتی ها به درستی پر نشدن پیغام بد ریکویست بده 
            //    return BadRequest(ModelState);
            //}
            var isExist = _userService.IsExistUserName(user.UserName,0);
            if (!isExist)
            {
                user = _userService.CreateUser(user);
                if (user != null)
                {

                    return CreatedAtAction("GetCustomer", new { id = user.Id }, user);
                }

            }

            return Json("نام کاربری موجود است.");
        }

        [HttpGet]
        public IActionResult LoginUser(string UserName, string password)
        {
            var user = _userService.GetUserByUserNameAndPassword(UserName, password);
            if (user != null)
            {
                return PartialView(user);

            }
            ModelState.AddModelError("Name", "نام کاربری معتبر نمیباشد.");
            return Json("Error");
        }

        [HttpPost]
        public IActionResult UpdateUser(SimpleBank.DataLayer.Entities.User.User user)
        {
            try
            {
                if (user == null || user.Id == null || user.Id <= 0)
                    return Ok(new ActionResultDtoViewModel { IsSuccess = false, Message = "اطلاعات کاربر نامعتبر است" });


                if (_userService.IsExistUserName(user.UserName, user.Id))
                    return Ok(new ActionResultDtoViewModel { IsSuccess = false, Message = "نام کاربری تکراری است" });
                

                _userService.UpdateUser(user);

                return Ok(new ActionResultDtoViewModel { IsSuccess = true, Message = "کاربر با موفقیت ویرایش شد" });
            }
            catch (Exception ex)
            {
                return Ok(new ActionResultDtoViewModel { IsSuccess = false, Message = ex.Message });
            }
        }


        [HttpPost]

        public IActionResult RemoveUser(long userId)
        {
            try
            {
                if ( userId != null && userId > 0)
                {
                    _userService.RemoveUser(userId);
                    return Json("Success");

                }

                return Json("Error");
            }
            catch (Exception ex)
            {
                return Json(ex.ToString());
            }
        }
    }
}
