using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleBank.DataLayer.Entities
{
    public class Account
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }
        public long OwnerId { get; set; }  // foreign key به User
        public string CardNumber { get; set; } = null!;
        public long Balance { get; set; }
        public string Currency { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public bool IsDelete { get; set; }=false;
        //Relation
        public SimpleBank.DataLayer.Entities.User.User Owner { get; set; } = null!;
        public ICollection<Entry> Entries { get; set; } = new List<Entry>();
        public ICollection<Transfer> TransfersFrom { get; set; } = new List<Transfer>();
        public ICollection<Transfer> TransfersTo { get; set; } = new List<Transfer>();
    }
}
