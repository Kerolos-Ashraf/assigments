using Demo_Session03_MVC_DAL.Data.Contexets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_Session03_MVC_DAL.Reposatory
{
    internal class DepartmentReposatory(ApplicationDBContexts context) //High Level Model
    {
        private readonly ApplicationDBContexts _contexts = context;

        public Department? GetById(int id)
        {
            var departmen = _contexts.Departments.Find(id);
            return departmen;
        }

        //Get All Departments
        //Add Department
        //Update Departmnet
        //Delete Department

    }
}
