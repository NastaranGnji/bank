using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleBank.DataLayer.Entities
{
    public class Transfer
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }
        public long FromAccountId { get; set; }  
        public long ToAccountId { get; set; }    
        public long Amount { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsDelete { get; set; } = false;

        // Navigation Properties
        public Account FromAccount { get; set; } = null!;
        public Account ToAccount { get; set; } = null!;
    }
}
