using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleBank.Service.ViewModel
{
    public class ReportViewModel
    {
        public string CardNumber { get; set; } = null!;
        public long Id { get; set; }
        public long CurrentBalance { get; set; }
        public DateTime TransactionDate { get; set; }
        public string TransactionType { get; set; } = null!; 
        public long Amount { get; set; }
        public string? RelatedCardNumber { get; set; } 
    }
}
