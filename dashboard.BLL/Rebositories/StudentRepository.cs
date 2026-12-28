using dashboard.BLL.Interfaces;
using dashboard.DAL.Data.Contexts;
using dashboard.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace dashboard.BLL.Rebositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly DashboardDbContext _context;

        public StudentRepository(DashboardDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Student> GetAll()
        {
           return _context.Students.ToList();
        }

        public Student GetById(int id)
        {
            return _context.Students.Include(s => s.RequestCourses).ThenInclude(rc => rc.Course).FirstOrDefault(s => s.Id == id);
        }

        public int Add(Student student)
        {
            _context.Students.Add(student);
            return _context.SaveChanges();
        }

        public int Update(Student student)
        {
            _context.Students.Update(student);
            return _context.SaveChanges();
        }   
        

        public int Delete(int id)
        {
            var student = _context.Students.FirstOrDefault(s => s.Id == id);
            _context.Students.Remove(student);
            return _context.SaveChanges();
        }

        

        
    }
}
