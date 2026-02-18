using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleBank.DataLayer.Entities
{
    public class Transfer : DataAccessBaseEntity
    {
        //[Key]
        //[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        //public long Id { get; set; }
        public long FromAccountId { get; set; }  
        public long ToAccountId { get; set; }    
        public long Amount { get; set; }
        public DateTime CreatedAt { get; set; }
        public int Status { get; set; }
        // Navigation Properties
        public Account FromAccount { get; set; } = null!;
        public Account ToAccount { get; set; } = null!;
    }
}
