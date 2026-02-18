using Microsoft.AspNetCore.Mvc;
using SimpleBank.DataLayer.Entities;
using SimpleBank.Service.Services;
using SimpleBank.Service.Services.Interface;
using SimpleBank.Service.ViewModel;

namespace SimpleBank.Areas.User
{
    [Area("User")]
    public class AccountController : Controller
    {
       
        private Service.Services.IAccountService _accountService;
        private IUserService _userService;
        public AccountController( Service.Services.IAccountService accountService, IUserService userService)
        {
          
            _accountService = accountService;
            _userService = userService;
        }
        public IActionResult Index()
        {
            return View();
        }

        #region Get
        [HttpGet]
        public IActionResult GetAll ()
        {
            var list =_accountService.GetAll();
            return View(list);
        }
        public Account GetById(long id)
        {
            if (id == 0) return null;
            return _accountService.GetById(id);
        }

        #endregion
        #region Create
        [HttpPost]
        public IActionResult CreateAccount(SimpleBank.DataLayer.Entities.Account account)
        {
            if (account == null || string.IsNullOrWhiteSpace(account.CardNumber)|| account.OwnerId==null || account.OwnerId == 0) 
            { return Ok(new ActionResultDtoViewModel { IsSuccess = false, Message = "اطلاعات نامعتبر است." }); }
            if(account.OwnerId != null || account.OwnerId > 0) {
                var user = _userService.GetById(account.OwnerId);
                if (user == null) { return Ok(new ActionResultDtoViewModel { IsSuccess = false, Message = "یوزر ثبت نشده است." }); }

            }
            _accountService.Add(account);
            return Ok(new ActionResultDtoViewModel { IsSuccess = true, Message = "اطلاعات با موفقیت ذخیره شد" });
        }
        #endregion
        #region Update
        [HttpPost]
        public IActionResult UpdateAccount(SimpleBank.DataLayer.Entities.Account account)
        {
            if (account == null) { return Ok(new ActionResultDtoViewModel { IsSuccess = false, Message = "اطلاعات نامعتبر است." }); }
            _accountService.Update(account);
            return Ok(new ActionResultDtoViewModel { IsSuccess = true, Message = "اطلاعات با موفقیت ویرایش شد" });
        }
        #endregion
        #region Remove
        [HttpPost]
        public IActionResult RemoveAccount(long accountId)
        {
            if (accountId == null || accountId==0) { return Ok(new ActionResultDtoViewModel { IsSuccess = false, Message = "اطلاعات نامعتبر است." }); }
            _accountService.Delete(accountId);
            return Ok(new ActionResultDtoViewModel { IsSuccess = true, Message = "اطلاعات با موفقیت حذف شد" });
        }
        #endregion
    }
}
