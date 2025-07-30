using Domain.Models;
using Service.Services;
using Service.Services.Helpers.Constants;
using Service.Services.Helpers.Exceptions;
using Service.Services.Interfaces;

namespace CourseApplication.Controller
{
    public class StudentController
    {
        private readonly IStudentService _studentService;

        private readonly IGroupService _groupService;

        public StudentController()
        {
            _studentService = new StudentService();
            _groupService = new GroupService();
        }

        public void GetAllStudents()
        {
            var students = _studentService.GetAllStudents();
            if (students.Count() == 0)
            {
                Console.WriteLine("Not found any student");
            }

            foreach (var item in students)
            {
                Console.WriteLine($"{item.Id}: {item.Name} {item.Surname}, {item.Age}: {item.Group.Name}, {item.Email}");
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

            char[] wrongElementsName = [' ', '!', '@', '#', '$', '%', '^', '&', '*', '(', ')', '-', '_', '=', '+', '~', '~', '<', '>', ',', '.', '/', '?', ';', ':', '"', '{', '}', '[', ']', '"'];
            if (name.Any(m => wrongElementsName.Contains(m)))
            {
                Console.WriteLine(ValidationMessages.FormatWrong);
                goto Name;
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

            char[] wrongElementsSurname = [' ', '!', '@', '#', '$', '%', '^', '&', '*', '(', ')', '-', '_', '=', '+', '~', '~', '<', '>', ',', '.', '/', '?', ';', ':', '"', '{', '}', '[',']', '"'];
            if (surname.Any(m => wrongElementsSurname.Contains(m)))
            {
                Console.WriteLine(ValidationMessages.FormatWrong);
                goto Surname;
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

            char[] wrongElementsAge = [' ', '!', '@', '#', '$', '%', '^', '&', '*', '(', ')', '-', '_', '=', '+', '~', '~', '<', '>', ',', '.', '/', '?', ';', ':', '"', '{', '}', '[', ']', '"'];
            if (agestr.Any(m => wrongElementsAge.Contains(m)))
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

            char[] wrongElementsEmail = [' ', '#', '$', '%', '^', '&', '*', '(', ')', '=', '~', '<', '>', ',', '/', '?', ';', ':', '"', '{', '}', '[', ']'];

            if (agestr.Any(m => wrongElementsEmail.Contains(m)))
            {
                Console.WriteLine(ValidationMessages.FormatWrong);
                goto Email;
            }

            Console.WriteLine("Select one group id which you wanna study:");
            var groups = _groupService.GetAll();

            foreach (var item in groups)
            {
                Console.WriteLine($"{item.Id}: {item.Name},{item.Room}: {item.Teacher}");
            }

            GroupId: string groupId = Console.ReadLine();
            int id;
            bool IsCorrectIdFormat = int.TryParse(groupId, out id);
            if (IsCorrectIdFormat)
            {
                try
                {
                    //eger hecbir grup yoxdursa notfound. En azi bir qrup varsa ve sehv secdise Please correct sec yazilsin.
                    var response = _groupService.GetById(id);
                    _studentService.Create(new Student { Name = name, Email = email, Surname = surname, Age = age, Group = response });
                    Console.WriteLine(ValidationMessages.Success);
                }
                catch (NotFoundExceptions ex)
                {
                    Console.WriteLine(ex.Message);
                }

            }
            else
            {
                Console.WriteLine(ValidationMessages.FormatWrong);
                goto GroupId;
            }

            

            //while (true)
            //{
            //    Console.WriteLine("Enter group id:");
            //    string idstr = Console.ReadLine();
            //    if (string.IsNullOrWhiteSpace(idstr) || !int.TryParse(idstr, out int id))
            //    {
            //        Console.WriteLine(ValidationMessages.FormatWrong);
            //        continue;
            //    }

            //    try
            //    {
            //        var group = _groupService.GetById(id);
            //        if (group == null)
            //        {
            //            Console.WriteLine("Group not found.");
            //            continue;
            //        }
            //        break;
            //    }
            //    catch (NotFoundExceptions ex)
            //    {
            //        Console.WriteLine(ex.Message);
            //    }
            //}

            //_studentService.Create(new Student
            //{
            //    Name = name,
            //    Surname = surname,
            //    Email = email,
            //    Age = age,
            //    Group = new Domain.Models.Group { Id = id}
            //});

            //Console.WriteLine(ValidationMessages.Success);


        }

        public void DeleteStudent()
        {
            Console.WriteLine("Enter student id:");
            Id: string idstr = Console.ReadLine();

            try
            {
                if (string.IsNullOrWhiteSpace(idstr))
                {
                    Console.WriteLine(ValidationMessages.Required);
                    goto Id;
                }

                if (int.TryParse(idstr,out int id))
                {
                    _studentService.Delete(id);
                    Console.WriteLine(ValidationMessages.Success);
                }
                else
                {
                    Console.WriteLine(ValidationMessages.FormatWrong);
                    goto Id;
                }
            }
            catch (NotFoundExceptions ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void GetStudentsByNameOrSurname()
        {
            Console.WriteLine("Enter student fullName:");
            FullName: string fullName = Console.ReadLine();
            var students = _studentService.GetStudentsByNameOrSurname(fullName);

            if (string.IsNullOrWhiteSpace(fullName))
            {
                Console.WriteLine(ValidationMessages.Required);
                goto FullName;
            }

            try
            {
                if(students.Count() == 0)
                {
                    throw new NotFoundExceptions("NotFound");
                }
                else
                {
                    foreach (var item in students)
                    {
                        Console.WriteLine($"{item.Id}: {item.Name} {item.Surname}, {item.Age}: {item.Group.Name}, {item.Email}");
                    }
                }
            }
            catch (NotFoundExceptions ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void GetStudentsByGroupName()
        {
            Console.WriteLine("Enter search group name:");
            GroupName: string groupName = Console.ReadLine();
            var students = _studentService.GetStudentsByGroupName(groupName);

            if (string.IsNullOrWhiteSpace(groupName))
            {
                Console.WriteLine(ValidationMessages.Required);
                goto GroupName;
            }

            try
            {

                if(students.Count() > 0)
                {
                    foreach (var item in students)
                    {
                        Console.WriteLine($"{item.Id}: {item.Name} {item.Surname}, {item.Age}: {item.Group.Name}, {item.Email}");
                    }
                }
                else
                {
                    throw new NotFoundExceptions("Notfound");
                }                
            }
            catch (NotFoundExceptions ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void GetStudentsByGroupId()
        {
            //GetAllGroups elave eleki qruplar goz onunde olsun hele id secilsin.
            //Diger yerlerde hardaki buna ehtiyac varsa elave ele(cedvele salsan daha yaxsi olar)(HAMISINI BITIRENDEN SONRA YAZ!!!!!!!!!!!!)
            Console.WriteLine("Enter group id:");
            groupId: string groupIdstr = Console.ReadLine();
            

            if (string.IsNullOrWhiteSpace(groupIdstr))
            {
                Console.WriteLine(ValidationMessages.Required);
                goto groupId;
            }

            if(int.TryParse(groupIdstr, out int groupId))
            {
                var students = _studentService.GetStudentsByGroupId(groupId);

                foreach (var item in students)
                {
                    Console.WriteLine($"{item.Id}: {item.Name} {item.Surname}, {item.Age}: {item.Group.Name}, {item.Email}");
                }

                try
                {
                    if(students.Count() == 0)
                    {
                        throw new NotFoundExceptions("NotFound"); 
                    }
                }
                catch (NotFoundExceptions ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
            else
            {
                Console.WriteLine(ValidationMessages.FormatWrong);
                goto groupId;
            }
        }
    }
}
