using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Demo_Session03_MVC_BLL.DTOs;
using Demo_Session03_MVC_BLL.Factories;
using Demo_Session03_MVC_DAL.Data.Contexets;
using Demo_Session03_MVC_DAL.Models;
using Demo_Session03_MVC_DAL.Reposatory;
namespace Demo_Session03_MVC_BLL.Services;

public class DepartmentService(IDepartmentReposatory _DepartmentReposatory) : IDepartmentService
{
    //Get All Departments

    public IEnumerable<DepartmentDto> GetAllDepartments()
    {
        var depts = _DepartmentReposatory.GetAll();
        var DepartmentsToReturn = depts.Select(d => d.ToDepartmentDto()); //Extension Method

        return DepartmentsToReturn;
    }

    public DepartmentDetailsDto GetById(int id)
    {
        var dept = _DepartmentReposatory.GetById(id);
        //if (dept == null) return null;
        //else
        //{
        //    var DeptToReturn = new DepartmentDetailsDto()
        //    {
        //        ID = dept.Id,
        //        Name = dept.Name,
        //        Code = dept.Code,
        //        CreattedBy = dept.CreatedBy,

        //        IsDeleted = dept.IsDeleted,
        //        LastModifiedBy = dept.LastModifiedBy,
        //        DateOfCreation = DateOnly.FromDateTime(dept.CreatedOn),
        //        LastModifiedOn = DateOnly.FromDateTime(dept.LastModifiedOn),
        //    };
        //    return DeptToReturn;
        //}

        //Manual Mapping
        //-constractor mapping
        //-Extension method
        //Auto mapper

        //return dept is null ? null : new DepartmentDetailsDto()
        //{ 
        //        ID = dept.Id,
        //        Name = dept.Name,
        //        Code = dept.Code,
        //        CreattedBy = dept.CreatedBy,
        //        IsDeleted = dept.IsDeleted,
        //        LastModifiedBy = dept.LastModifiedBy,
        //        DateOfCreation = DateOnly.FromDateTime(dept.CreatedOn),
        //        LastModifiedOn = DateOnly.FromDateTime(dept.LastModifiedOn),

        //};

        /*return dept is null ? null : new DepartmentDetailsDto(dept); */// Constructor Mapping
        return dept is null ? null : dept.ToDepartmentDetailsDto(); //Extension Method Mapping


    }

    public int AddDepartment(CreatedDepartmentDto deptDto)
    {
        return _DepartmentReposatory.add(deptDto.ToEntity());
    }

    public int UpdateDepartment(UpdateDepartmentDto deptDto)
    {
        return _DepartmentReposatory.update(deptDto.ToEntity());
    }

    public bool DeleteDepartment(int id)
    {
        var department = _DepartmentReposatory.GetById(id);
        if (department is null) { return false; }
        else
        {
            var res = _DepartmentReposatory.remove(department);
            return res > 0 ? true : false;
        }
    }



}
