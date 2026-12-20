using L3_GlobenSchoolApp.Services;

namespace L3_GlobenSchoolApp.UI
{
    internal class Menu
    {
        private readonly StudentService _studentService = new StudentService();
        private readonly StudentView _studentView = new StudentView();
        private readonly StaffService _staffService = new StaffService();
        private readonly StaffView _staffView = new StaffView();

        public void Run()
        {
            bool isRunning = true;

            while (isRunning)
            {
                Console.Clear();
                Console.WriteLine("\n\tGloben School Database");
                Console.WriteLine("\n[1]. Fetch all students");
                Console.WriteLine("[2]. Fetch students by class");
                Console.WriteLine("[3]. Add new student");
                Console.WriteLine("[4]. Fetch staff");
                Console.WriteLine("[5]. Add new staff member");
                Console.WriteLine("[0]. Exit");
                Console.Write("Select: ");

                int menuChoice;

                if (!int.TryParse(Console.ReadLine(), out menuChoice))
                {
                    Console.WriteLine("Invalid. I need a number.");
                    continue;
                }

                switch (menuChoice)
                {
                    case 1:
                        {
                            string sortBy = _studentView.ReadSortBy();
                            bool ascending = _studentView.ReadSortOrder();

                            var students = _studentService.GetAllStudents(sortBy, ascending);

                            _studentView.DisplayStudents(students);
                        }
                        break;
                    case 2:
                        {
                            var classes = _studentService.GetAllClasses();

                            _studentView.DisplayClasses(classes);

                            int classId = _studentView.ReadClassChoice(classes);

                            string sortBy = _studentView.ReadSortBy();
                            bool ascending = _studentView.ReadSortOrder();

                            var students = _studentService.GetStudentsByClass(classId, sortBy, ascending);

                            _studentView.DisplayStudents(students);
                        }
                        break;

                    case 3:
                        {
                            var classes = _studentService.GetAllClasses();

                            var student = _studentView.ReadStudentDetails(classes);

                            _studentService.AddStudent(student);

                            Console.WriteLine("Student successfully added.");
                        }
                        break;
                    case 4:

                        Console.WriteLine("\n[1]. Fetch all staff");
                        Console.WriteLine("[2]. Fetch staff by role");
                        Console.Write("Select: ");

                        string? input = Console.ReadLine();

                        if (input == "1")
                        {
                            var staff = _staffService.GetAllStaff();

                            _staffView.DisplayStaff(staff);
                        }
                        else if (input == "2")
                        {
                            var roles = _staffService.GetAllRoles();

                            _staffView.DisplayRoles(roles);

                            int roleId = _staffView.ReadRoleChoice(roles);

                            var staff = _staffService.GetStaffByRole(roleId);

                            _staffView.DisplayStaff(staff);
                        }
                        else
                        {
                            Console.WriteLine("Invalid selection.");
                        }

                        break;
                    case 5:
                        // TODO: ADD new staff
                        break;

                    case 0:
                        isRunning = false;
                        break;
                    default:
                        Console.WriteLine("Invalid menu choice. Please try again.");
                        break;
                }
            }
        }
    }
}
