using Demo_Session03_MVC_BLL.DTOs;
using Demo_Session03_MVC_DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_Session03_MVC_BLL.Factories
{
    static class DepartmentFactories
    {
        public static DepartmentDto ToDepartmentDto(this Department department)
        {
            return new DepartmentDto()
            {
                DeptID = department.Id,
                Name = department.Name,
                Code = department.Code,
                Description = department.Description,
                DateOfCreation = DateOnly.FromDateTime(department.CreatedOn)
            };
        }
        public static DepartmentDetailsDto ToDepartmentDetailsDto(this Department dept)
        {
            return new DepartmentDetailsDto() 
            {
                ID = dept.Id,
                Name = dept.Name,
                Code = dept.Code,
                CreattedBy = dept.CreatedBy,
                IsDeleted = dept.IsDeleted,
                LastModifiedBy = dept.LastModifiedBy,
                DateOfCreation = DateOnly.FromDateTime(dept.CreatedOn),
                LastModifiedOn = DateOnly.FromDateTime(dept.LastModifiedOn),
            };
        }
        public static Department ToEntity(this CreatedDepartmentDto dto)
        {
            return new Department()
            {
                Name = dto.Name,
                Code = dto.Code,
                Description = dto.Description,
                CreatedOn = dto.DateOfCreatio.ToDateTime(new TimeOnly())
            };
        }

        public static Department ToEntity(this UpdateDepartmentDto dto)
        {
            return new Department()
            {
                Id = dto.id,
                Name = dto.Name,
                Code = dto.Code,
                Description = dto.Description,
                CreatedOn = dto.DateOfCreatio.ToDateTime(new TimeOnly())
            };
        }



    }
}
