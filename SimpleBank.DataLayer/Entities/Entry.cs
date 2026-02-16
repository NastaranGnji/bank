using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleBank.DataLayer.Entities
{
    public class Entry
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }
        public long AccountId { get; set; } 
        public long Amount { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsDelete { get; set; } = false;
        // Relation
        public Account Account { get; set; } = null!;
    }
}
