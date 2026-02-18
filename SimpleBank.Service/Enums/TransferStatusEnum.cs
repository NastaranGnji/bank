using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleBank.Service.Enums
{
    public enum TransferStatusEnum
    {
 
        [Display(Name = "تایید اولیه")]
        InitialApproval = 1,
        [Display(Name = "تایید نهایی")]
        FinalApproval = 2
    }
}
