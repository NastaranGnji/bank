using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleBank.Service.Enums
{
    public enum EntryTypeEnum
    {
 
        [Display(Name = "واریز")]
        Deposit = 1,
        [Display(Name = "برداشت")]
        Withdraw = 2
    }
}
