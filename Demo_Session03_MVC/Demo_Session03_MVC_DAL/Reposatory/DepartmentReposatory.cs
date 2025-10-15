using Demo_Session03_MVC_DAL.Data.Contexets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_Session03_MVC_DAL.Reposatory
{
    public class DepartmentReposatory(ApplicationDBContext context) : IDepartmentReposatory
    //High Level Model
    {
        private readonly ApplicationDBContext _contexts = context;

        public Department? GetById(int id)
        {
            var departmen = _contexts.Departments.Find(id);
            return departmen;
        }


        //Get All Departments
        public IEnumerable<Department> GetAll(bool withTracking = false)
        {
            if (withTracking) return _contexts.Departments.ToList();
            else return _contexts.Departments.AsNoTracking().ToList();
        }

        //Add Department

        public int add(Department department)
        {
            _contexts.Departments.Add(department);
            return _contexts.SaveChanges();
        }
        //Update Departmnet
        public int update(Department department)
        {
            _contexts.Departments.Update(department);
            return _contexts.SaveChanges();
        }
        //Remove Department
        public int remove(Department department)
        {
            _contexts.Departments.Remove(department);
            return _contexts.SaveChanges();
        }


    }
}
