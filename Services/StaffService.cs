using L3_GlobenSchoolApp.Data;
using L3_GlobenSchoolApp.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace L3_GlobenSchoolApp.Services
{
    internal class StaffService
    {
        public List<Staff> GetAllStaff()
        {
            using (var context = new GlobenSchoolDbContext())
            {
                return context.Staff
                    .Include(s => s.Role)
                    .ToList();
            }
        }
        public List<Role> GetAllRoles()
        {
            using (var context = new GlobenSchoolDbContext())
            {
                return context.Roles
                    .OrderBy(r => r.Name)
                    .ToList();
            }
        }
        public List<Staff> GetStaffByRole(int roleId)
        {
            using (var context = new GlobenSchoolDbContext())
            {
                return context.Staff
                    .Include(s => s.Role)
                    .Where(s => s.RoleId == roleId)
                    .ToList();
            }
        }

    }
}
