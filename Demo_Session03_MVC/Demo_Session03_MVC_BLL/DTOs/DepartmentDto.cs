using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_Session03_MVC_BLL.DTOs
{
    public class DepartmentDto
    {
        public int DeptID { get; set; }
        public string Name { get; set; }
        public int Code { get; set; }
        public string Description { get; set; }
        public DateOnly DateOfCreation { get; set; }

    }
}
