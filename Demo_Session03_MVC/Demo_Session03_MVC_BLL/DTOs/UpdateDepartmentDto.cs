using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_Session03_MVC_BLL.DTOs
{
    public class UpdateDepartmentDto
    {
        public int id { get; set; }
        public string Name { get; set; }
        public int Code { get; set; }
        public DateOnly DateOfCreatio { get; set; }
        public string Description { get; set; }
    }
}
