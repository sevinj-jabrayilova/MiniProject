using Repository.Repositories.Interfaces;
using Service.Services;
using Service.Services.Helpers.Constants;
using Service.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseApplication.Controller
{
    public class StudentController
    {
        private readonly IStudentService _studentService;

        public StudentController()
        {
            _studentService = new StudentService();
        }

        public void GetAllStudents()
        {
            var datas = _studentService.GetAllStudents();

            foreach (var item in datas)
            {
                Console.WriteLine($"{item.Id}: {item.Name} {item.Surname}, {item.Age}: {item.Group}, {item.Email}");
            }
        }

        public void CreateStudent()
        {
            Console.WriteLine("Enter student name:");
            Name: string name = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine(ValidationMessages.Required);
                goto Name;
            }

            for (int i = 0; name.Length > i; i++)
            {
                if (name[i] >= '0' && name[i] <= '9')
                {
                    Console.WriteLine(ValidationMessages.FormatWrong);
                    goto Name;
                }
            }

            for (int i =0; name.Length > i; i++)
            {
                if (name[i] == ' ')
                {
                    Console.WriteLine(ValidationMessages.FormatWrong);
                    goto Name;
                }
            }


            Console.WriteLine("Emter student surname:");
            Surname: string surname = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(surname))
            {
                Console.WriteLine(ValidationMessages.Required);
                goto Surname;
            }

            for (int i = 0; surname.Length > i; i++)
            {
                if (surname[i] >= '0' && surname[i] <= '9')
                {
                    Console.WriteLine(ValidationMessages.FormatWrong);
                    goto Surname;
                }
            }

            for (int i = 0; surname.Length > i; i++)
            {
                if (surname[i] == ' ')
                {
                    Console.WriteLine(ValidationMessages.FormatWrong);
                    goto Surname;
                }
            }


            Console.WriteLine("Enter student age:");
            Age: string agestr = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(agestr))
            {
                Console.WriteLine(ValidationMessages.Required);
                goto Age;
            }

            if (int.TryParse(agestr, out int age) != true)
            {
                Console.WriteLine(ValidationMessages.FormatWrong);
                goto Age;
            }


            Console.WriteLine("Enter student email:");
            Email: string email = Console.ReadLine();

            if (string.IsNullOrWhiteSpace (email))
            {
                Console.WriteLine(ValidationMessages.Required);
                goto Email;
            }

            int count = 0;

            for (int i = 0; email.Length > i; i++)
            {
                if (email[i] == '@')
                {
                    count ++;
                    break;
                }
            }
            if (count != 1)
            {
                Console.WriteLine(ValidationMessages.FormatWrong);
                goto Email;
            }


            Console.WriteLine("Enter student group:");
            Group: string group = Console.ReadLine();

            if(string.IsNullOrWhiteSpace(group))
            {
                Console.WriteLine(ValidationMessages.Required);
                goto Group;
            }

            Console.WriteLine(ValidationMessages.Success);


        }
    }
}
