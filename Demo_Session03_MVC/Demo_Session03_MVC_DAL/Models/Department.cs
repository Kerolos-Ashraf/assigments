using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_Session03_MVC_DAL.Models
{
    public class Department:BaseEntity
    {
        public string Name { get; set; } = null!;
        public int Code { get; set; } = null!;
        public string? Description { get; set; };
    }
}
