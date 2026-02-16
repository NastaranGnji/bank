using Microsoft.AspNetCore.Mvc;
using SimpleBank.DataLayer.Entities;
using SimpleBank.Service.Services.Interface;

namespace SimpleBank.Areas.Transfers.Controllers
{
    [Area("Transfers")]
    public class TransfersController : Controller
    {
        private ITransferService _transferService;
        public TransfersController(ITransferService transferService)
        {
            _transferService = transferService;
        }
        public IActionResult Index()
        {
            return View();
        }

        #region Get
        [HttpGet]
        public IActionResult GetById(long id)
        {
            var transfer = _transferService.GetById(id);
            if (transfer == null) return NotFound();
            return Ok(transfer);
        }
        #endregion
        #region Create
        [HttpPost]
        public IActionResult Create(Transfer transfer)
        {
            if (transfer == null || transfer.Amount <= 0)
            {
                return BadRequest("اطلاعات نامعتبر است.");
            }

            try
            {
                var result = _transferService.CreateTransfer(
                    transfer.FromAccountId,
                    transfer.ToAccountId,
                    transfer.Amount
                );
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        #endregion
        #region Update
        [HttpPost]
        public IActionResult Update(long id, long newAmount)
        {
            try
            {
                var updated = _transferService.UpdateTransfer(id, newAmount);
                return Ok(updated);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion
        #region Cancle
        public IActionResult Cancel(long id)
        {
            try
            {
                _transferService.CancelTransfer(id);
                return Ok("تراکنش لغو شد");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion

        #region Update
        [HttpPost]
        public IActionResult Updatetest(long id, long newAmount)
        {
            try
            {
                var updated = _transferService.UpdateTransfer(id, newAmount);
                return Ok(updated);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion
    }
}
