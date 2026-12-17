using dashboard.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace dashboard.BLL.Interfaces
{
    public interface IDepartmentRepository
    {
        IEnumerable<Department> GetAllDepartments();
        Department? GetDepartmentById(int id);
        int AddDepartment(Department department);
        int DeleteDepartment(Department department);
        int UpdateDepartment(Department department);
    }
}
