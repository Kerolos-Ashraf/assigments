using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Demo_Session03_MVC_DAL.Data.Contexets;
namespace Demo_Session03_MVC_BLL
{
    public class DepartmentService
    {
        public DepartmentService()
        {
            ApplicationDBContexts contexts = new ApplicationDBContexts(); //XXXX

        }

        public void UpdateDepartment(int id /*DepartmentViewModel*/)
        {
            //GET DEPARTMENT FROM MODEL BY GIVEN ID
            //CALL REPOSATORY.GET BY ID
        }
    }
}
