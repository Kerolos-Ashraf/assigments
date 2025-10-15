using Demo_Session03_MVC_DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_Session03_MVC_BLL.DTOs
{
    public class DepartmentDetailsDto
    {
        //public DepartmentDetailsDto(Department dept)
        //{//Set Values of current object : this --> from department 
        //    ID = dept.Id;
        //    Name = dept.Name;
        //    Code = dept.Code;
        //    CreattedBy = dept.CreatedBy;
        //    IsDeleted = dept.IsDeleted;
        //    LastModifiedBy = dept.LastModifiedBy;
        //    DateOfCreation = DateOnly.FromDateTime(dept.CreatedOn);
        //    LastModifiedOn = DateOnly.FromDateTime(dept.LastModifiedOn);
        //}


        public int ID { get; set; }
        public string Name { get; set; }
        public int Code { get; set; }
        public string Description { get; set; }
        public DateOnly DateOfCreation { get; set; }
        public int CreattedBy { get; set; }
        public int LastModifiedBy { get; set; }
        public DateOnly LastModifiedOn { get; set; }
        public bool IsDeleted { get; set; }
    }
}
