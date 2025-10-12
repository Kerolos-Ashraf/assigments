using Demo_Session03_MVC_BLL;
namespace Demo_Session03_MVC_PL.Controllers
{
    public class DepartmentController
    {
        //DepartmentServices used across all actions
        //EmployeeServices --> assign manager : This service needed only one action

        public DepartmentController(DepartmentService department) //call service department service
        {
            
        }// ASK CLR CREATE CREATE OBJECT FROM DEPARTMENT_SEVICE
    }
}
