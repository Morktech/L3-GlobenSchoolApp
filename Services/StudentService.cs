using L3_GlobenSchoolApp.Data;
using System;
using System.Collections.Generic;
using System.Text;
using L3_GlobenSchoolApp.Models;

namespace L3_GlobenSchoolApp.Services
{
    internal class StudentService
    {
        public List<Student> GetAllStudents(string sortBy, bool ascending)
        {
            using (var context = new GlobenSchoolDbContext())
            {
                IQueryable<Student> students = context.Students;

                students =
                    SortStudents(students, sortBy, ascending);

                return students.ToList();
            }
        }
        private IQueryable<Student> SortStudents(IQueryable<Student> students, string sortBy, bool ascending)
        {
            if (sortBy == "FirstName")
            {
                if (ascending)
                {
                    students = students.OrderBy(s => s.FirstName);
                }
                else
                {
                    students = students.OrderByDescending(s => s.FirstName);
                }
            }
            else if (sortBy == "LastName")
            {
                if (ascending)
                {
                    students = students.OrderBy(s => s.LastName);
                }
                else
                {
                    students = students.OrderByDescending(s => s.LastName);
                }
            }

            return students;
        }
        public List<Class> GetAllClasses()
        {
            using (var context = new GlobenSchoolDbContext())
            {
                return context.Classes
                    .OrderBy(c => c.Name)
                    .ToList();
            }
        }
        public List<Student> GetStudentsByClass(int classId, string sortBy, bool ascending)
        {
            using (var context = new GlobenSchoolDbContext())
            {
                IQueryable<Student> students = context.Students
                    .Where(s => s.ClassId == classId);

                students = SortStudents(students, sortBy, ascending);

                return students.ToList();
            }
        }
        public void AddStudent(Student student)
        {
            using (var context = new GlobenSchoolDbContext())
            {
                context.Students.Add(student);

                context.SaveChanges();
            }
        }
    }
}
