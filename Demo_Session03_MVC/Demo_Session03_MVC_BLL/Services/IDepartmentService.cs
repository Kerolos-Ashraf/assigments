using Demo_Session03_MVC_BLL.DTOs;

namespace Demo_Session03_MVC_BLL.Services
{
    public interface IDepartmentService
    {
        int AddDepartment(CreatedDepartmentDto deptDto);
        bool DeleteDepartment(int id);
        IEnumerable<DepartmentDto> GetAllDepartments();
        DepartmentDetailsDto GetById(int id);
        int UpdateDepartment(UpdateDepartmentDto deptDto);
    }
}