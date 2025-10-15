
namespace Demo_Session03_MVC_DAL.Reposatory
{
    public interface IDepartmentReposatory
    {
        int add(Department department);
        IEnumerable<Department> GetAll(bool withTracking = false);
        Department? GetById(int id);
        int remove(Department department);
        int update(Department department);
    }
}