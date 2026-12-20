using L3_GlobenSchoolApp.Models;

namespace L3_GlobenSchoolApp.UI
{
    internal class StaffView
    {
        public void DisplayStaff(List<Staff> staff)
        {
            foreach (var staffMember in staff)
            {
                Console.WriteLine($"{staffMember.StaffId} | {staffMember.FirstName} {staffMember.LastName} - {staffMember.Role.Name}");
            }
        }
        public void DisplayRoles(List<Role> roles)
        {
            Console.WriteLine("\nRoles:");

            foreach (var role in roles)
            {
                Console.WriteLine($"[{role.RoleId}] | {role.Name}");
            }
        }
        public int ReadRoleChoice(List<Role> roles)
        {
            while (true)
            {
                Console.Write("Select role: ");

                if (int.TryParse(Console.ReadLine(), out int roleId))
                {
                    if (roles.Any(r => r.RoleId == roleId))
                    {
                        return roleId;
                    }
                }

                Console.WriteLine("Invalid role selection. Try again.");
            }
        }
    }
}
