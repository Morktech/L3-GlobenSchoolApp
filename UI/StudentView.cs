using L3_GlobenSchoolApp.Models;

namespace L3_GlobenSchoolApp.UI
{
    internal class StudentView
    {
        public void DisplayStudents(List<Student> students)
        {
            Console.Clear();

            foreach (var student in students)
            {
                
                Console.WriteLine($"{student.FirstName} {student.LastName}");
            }

            Console.WriteLine("\nPress to continue!");
            Console.ReadKey();
        }
        public string ReadSortBy()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Find students by:");
                Console.WriteLine("[1]. First name");
                Console.WriteLine("[2]. Last name");
                Console.Write("Select: ");

                string? input = Console.ReadLine();

                if (input == "1")
                {
                    return "FirstName";
                }
                else if (input == "2")
                {
                    return "LastName";
                }

                Console.WriteLine("Invalid selection. Try again.");
            }
        }
        public bool ReadSortOrder()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Sort by:");
                Console.WriteLine("[1]. Ascending");
                Console.WriteLine("[2]. Descending");
                Console.Write("Select: ");

                string? input = Console.ReadLine();

                if (input == "1")
                {
                    return true;
                }
                else if (input == "2")
                {
                    return false;
                }

                Console.WriteLine("Invalid selection. Try again.");
            }
        }
        public void DisplayClasses(List<Class> classes)
        {
            Console.WriteLine("\nClasses:");

            foreach (var schoolClass in classes)
            {
                Console.WriteLine($"[{schoolClass.ClassId}]. {schoolClass.Name}");
            }
        }
        public int ReadClassChoice(List<Class> classes)
        {
            while (true)
            {
                Console.Write("Select class: ");

                if (int.TryParse(Console.ReadLine(), out int classId))
                {
                    if (classes.Any(c => c.ClassId == classId))
                    {
                        return classId;
                    }
                }

                Console.WriteLine("Invalid class selection. Try again.");
            }
        }
        public Student ReadStudentDetails(List<Class> classes)
        {
            Console.WriteLine("\nAdd new student");

            Console.Write("First name: ");
            string firstName = Console.ReadLine() ?? "";

            Console.Write("Last name: ");
            string lastName = Console.ReadLine() ?? "";

            Console.Write("Personal identity number: ");
            string personalIdentityNumber = Console.ReadLine() ?? "";

            DisplayClasses(classes);

            int classId = ReadClassChoice(classes);

            return new Student
            {
                FirstName = firstName,
                LastName = lastName,
                PersonalIdentityNumber = personalIdentityNumber,
                ClassId = classId
            };
        }
    }
}
