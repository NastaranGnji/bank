using System.ComponentModel.DataAnnotations;

namespace SimpleBank.Areas.User.Models
{
	public class UserViewModel
	{
		public long Id { get; set; }
		[Required(ErrorMessage = "لطفا {0} را وارد کنید")]
		public string UserName { get; set; }

		[Required(ErrorMessage = "لطفا {0} را وارد کنید")]
		public string Password { get; set; }

		public DateTime CreatedAt { get; set; } = DateTime.Now;
	}
}
