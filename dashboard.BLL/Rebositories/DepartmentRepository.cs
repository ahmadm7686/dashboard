using dashboard.BLL.Interfaces;
using dashboard.DAL.Data.Contexts;
using dashboard.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace dashboard.BLL.Rebositories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly DashboardDbContext _context;


        public DepartmentRepository(DashboardDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Department> GetAllDepartments()
        {
            return _context.Departments.Include(d => d.Courses).ToList();
        }

        public Department? GetDepartmentById(int id)
        {
            return _context.Departments.Include(d => d.Courses).FirstOrDefault(d=> d.Id == id);
        }
        public int AddDepartment(Department department)
        {
            _context.Departments.Add(department);
            return _context.SaveChanges();  
        }
        public int UpdateDepartment(Department department)
        {
            _context.Departments.Update(department);
            return _context.SaveChanges();
        }

        public int DeleteDepartment(Department department)
        {
            _context.Departments.Remove(department);
            return _context.SaveChanges();
        }

        

        

        
    }
}
