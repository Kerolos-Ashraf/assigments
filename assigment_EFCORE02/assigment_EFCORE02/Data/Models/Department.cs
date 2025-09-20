using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assigment_EFCORE02.Data.Models
{
    // 2) DataAnnotations
    [Table("Department")]
    public class Department
    {
        [Key]
        [Column("ID")]
        public int ID { get; set; }

        [Required, MaxLength(100)]
        public string? Name { get; set; }

        
        [Column("Ins_ID")]
        public int Ins_ID { get; set; }

        [Column("HiringDate", TypeName = "date")]
        public DateTime HiringDate { get; set; }
    }
}
