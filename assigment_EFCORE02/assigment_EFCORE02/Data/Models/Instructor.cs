using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assigment_EFCORE02.Data.Models
{
    // IEntityTypeConfiguration<T> config class
    public class Instructor
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public decimal Salary { get; set; }
        public string Adress { get; set; }         
        public decimal HourRateBouns { get; set; } 
        public int Dept_ID { get; set; }           
    }
}
