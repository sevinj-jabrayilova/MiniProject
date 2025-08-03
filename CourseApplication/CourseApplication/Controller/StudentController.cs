using Domain.Models;
using Service.Services;
using Service.Services.Helpers.Constants;
using Service.Services.Helpers.Exceptions;
using Service.Services.Interfaces;
using System.Xml.Linq;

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
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Not found any student");
                Console.ResetColor();
            }

            foreach (var item in students)
            {
                Console.WriteLine($"{item.Id}: {item.Name} {item.Surname}, {item.Age}: {item.Group.Name}, {item.Email}");
            }
        }

        public void CreateStudent()
        {
            var datas = _groupService.GetAll();
            if(datas.Count() == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Sorry but we have any groups");
                Console.ResetColor();
                return;
            }

            Console.WriteLine("Enter student name:");
            Name: string name = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ValidationMessages.Required);
                Console.ResetColor();
                goto Name;
            }

            for (int i = 0; name.Length > i; i++)
            {
                if (name[i] >= '0' && name[i] <= '9')
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(ValidationMessages.FormatWrong);
                    Console.ResetColor();
                    goto Name;
                }
            }

            char[] wrongElementsName = [' ', '!', '@', '#', '$', '%', '^', '&', '*', '(', ')', '-', '_', '=', '+', '~', '~', '<', '>', ',', '.', '/', '?', ';', ':', '"', '{', '}', '[', ']', '"'];
            if (name.Any(m => wrongElementsName.Contains(m)))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ValidationMessages.FormatWrong);
                Console.ResetColor();
                goto Name;
            }


            Console.WriteLine("Emter student surname:");
            Surname: string surname = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(surname))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ValidationMessages.Required);
                Console.ResetColor();
                goto Surname;
            }

            for (int i = 0; surname.Length > i; i++)
            {
                if (surname[i] >= '0' && surname[i] <= '9')
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(ValidationMessages.FormatWrong);
                    Console.ResetColor();
                    goto Surname;
                }
            }

            char[] wrongElementsSurname = [' ', '!', '@', '#', '$', '%', '^', '&', '*', '(', ')', '-', '_', '=', '+', '~', '~', '<', '>', ',', '.', '/', '?', ';', ':', '"', '{', '}', '[',']', '"'];
            if (surname.Any(m => wrongElementsSurname.Contains(m)))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ValidationMessages.FormatWrong);
                Console.ResetColor();
                goto Surname;
            }


            Console.WriteLine("Enter student age:");
            Age: string agestr = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(agestr))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ValidationMessages.Required);
                Console.ResetColor();
                goto Age;
            }

            if (int.TryParse(agestr, out int age) != true)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ValidationMessages.FormatWrong);
                Console.ResetColor();
                goto Age;
            }
            
            if(age > 50 || age < 16)
            {
                Console.WriteLine("we can not accept this student");
                goto Age;
            }

            char[] wrongElementsAge = [' ', '!', '@', '#', '$', '%', '^', '&', '*', '(', ')', '-', '_', '=', '+', '~', '~', '<', '>', ',', '.', '/', '?', ';', ':', '"', '{', '}', '[', ']', '"'];
            if (agestr.Any(m => wrongElementsAge.Contains(m)))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ValidationMessages.FormatWrong);
                Console.ResetColor();
                goto Age;
            }

            Console.WriteLine("Enter student email:");
            Email: string email = Console.ReadLine();

            if (string.IsNullOrWhiteSpace (email))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ValidationMessages.Required);
                Console.ResetColor();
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
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ValidationMessages.FormatWrong);
                Console.ResetColor();
                goto Email;
            }

            char[] wrongElementsEmail = [' ', '#', '$', '%', '^', '&', '*', '(', ')', '=', '~', '<', '>', ',', '/', '?', ';', ':', '"', '{', '}', '[', ']'];

            if (email.Any(m => wrongElementsEmail.Contains(m)))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ValidationMessages.FormatWrong);
                Console.ResetColor();
                goto Email;
            }

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Select one group id which you wanna study:");
            Console.ResetColor();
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
                    var response = _groupService.GetById(id);
                    _studentService.Create(new Student { Name = name, Email = email, Surname = surname, Age = age, Group = response });
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine(ValidationMessages.Success);
                    Console.ResetColor();
                }
                catch (NotFoundExceptions ex)
                {
                    Console.WriteLine(ex.Message);
                }

            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ValidationMessages.FormatWrong);
                Console.ResetColor();
                goto GroupId;
            }
        }

        public void DeleteStudent()
        {
            var datas = _studentService.GetAllStudents();

            if(datas.Count() == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Sorry but we have no students");
                Console.ResetColor();
                return;
            }

            GetAllStudents();

            Console.WriteLine("Enter student id:");
            Id: string idstr = Console.ReadLine();

            try
            {
                if (string.IsNullOrWhiteSpace(idstr))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(ValidationMessages.Required);
                    Console.ResetColor();
                    goto Id;
                }

                if (int.TryParse(idstr,out int id))
                {
                    _studentService.Delete(id);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine(ValidationMessages.Success);
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(ValidationMessages.FormatWrong);
                    Console.ResetColor();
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
            var datas = _studentService.GetAllStudents();

            if (datas.Count() == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Sorry but we have no students");
                Console.ResetColor();
                return;
            }

            Console.WriteLine("Enter student fullName:");
            FullName: string fullName = Console.ReadLine();
            var students = _studentService.GetStudentsByNameOrSurname(fullName);

            if (string.IsNullOrWhiteSpace(fullName))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ValidationMessages.Required);
                Console.ResetColor();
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
            var datas = _studentService.GetAllStudents();

            if (datas.Count() == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Sorry but we have no students");
                Console.ResetColor();
                return;
            }

            Console.WriteLine("Enter search group name:");
            GroupName: string groupName = Console.ReadLine();
            var students = _studentService.GetStudentsByGroupName(groupName);

            if (string.IsNullOrWhiteSpace(groupName))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ValidationMessages.Required);
                Console.ResetColor();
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
            var datas = _studentService.GetAllStudents();

            if (datas.Count() == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Sorry but we have no groups");
                Console.ResetColor();
                return;
            }

            _groupService.GetAll();

            Console.WriteLine("Enter group id:");
            groupId: string groupIdstr = Console.ReadLine();
            

            if (string.IsNullOrWhiteSpace(groupIdstr))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ValidationMessages.Required);
                Console.ResetColor();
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
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ValidationMessages.FormatWrong);
                Console.ResetColor();
                goto groupId;
            }
        }

        public void UpdateStudent()
        {
            var datas = _studentService.GetAllStudents();

            if (datas.Count() == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Sorry but we have no students");
                Console.ResetColor();
                return;
            }

            Console.ForegroundColor = ConsoleColor.Yellow;
            CorrectId: Console.WriteLine("Please, enter student id which you want to change:");
            Console.ResetColor();

            GetAllStudents();

            int id;
            Student student;

            while (true)
            {
                string idStr = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(idStr))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(ValidationMessages.Required);
                    Console.ResetColor();
                    continue;
                }

                if (!int.TryParse(idStr, out id))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(ValidationMessages.FormatWrong);
                    Console.ResetColor();
                    continue;
                }

                try
                {
                    student = _studentService.GetById(id);
                    break;
                }
                catch (NotFoundExceptions ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            // change student name
            Console.WriteLine($"Student name: {student.Name}");
            Console.Write("Enter new student name (you also can required here):");
            Name: string newName = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(newName))
            {
                newName = student.Name;
            }

            for (int i = 0; newName.Length > i; i++)
            {
                if (newName[i] >= '0' && newName[i] <= '9')
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(ValidationMessages.FormatWrong);
                    Console.ResetColor();
                    goto Name;
                }
            }

            char[] wrongElementsName = [' ', '!', '@', '#', '$', '%', '^', '&', '*', '(', ')', '-', '_', '=', '+', '~', '~', '<', '>', ',', '.', '/', '?', ';', ':', '"', '{', '}', '[', ']', '"'];
            if (newName.Any(m => wrongElementsName.Contains(m)))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ValidationMessages.FormatWrong);
                Console.ResetColor();
                goto Name;
            }

            // change student surname
            Console.WriteLine($"Student surname: {student.Surname}");
            Console.Write("Enter new student surname (you also can required here): ");
            Surname: string newSurname = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(newSurname))
            {
                newSurname = student.Surname;
            }

            for (int i = 0; newSurname.Length > i; i++)
            {
                if (newSurname[i] >= '0' && newSurname[i] <= '9')
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(ValidationMessages.FormatWrong);
                    Console.ResetColor();
                    goto Surname;
                }
            }

            char[] wrongElementsSurname = [' ', '!', '@', '#', '$', '%', '^', '&', '*', '(', ')', '-', '_', '=', '+', '~', '~', '<', '>', ',', '.', '/', '?', ';', ':', '"', '{', '}', '[', ']', '"'];
            if (newSurname.Any(m => wrongElementsSurname.Contains(m)))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ValidationMessages.FormatWrong);
                Console.ResetColor();
                goto Surname;
            }


            //change student age
            Console.WriteLine($"student age: {student.Age}");
            Console.Write("Enter new student age (you also can required here): ");
            Age: string age = Console.ReadLine();
            int newAge;

            if (string.IsNullOrWhiteSpace(age))
            {
                newAge = student.Age;
            }
            else if (!int.TryParse(age, out newAge))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ValidationMessages.FormatWrong);
                Console.ResetColor();
                goto Age;
            }

            if(newAge > 50 || newAge < 16)
            {
                Console.WriteLine("We can not accept this age student");
                return;
            }

            
            //change student email
            Console.WriteLine($"Student email: {student.Email}");
            Console.WriteLine("Enter new student email (you also can required here):");
            Email: string newEmail = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(newEmail))
            {
                newEmail = student.Email;
            }

            int count = 0;

            for (int i = 0; newEmail.Length > i; i++)
            {
                if (newEmail[i] == '@')
                {
                    count++;
                    break;
                }
            }
            if (count != 1)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ValidationMessages.FormatWrong);
                Console.ResetColor();
                goto Email;
            }

            char[] wrongElementsEmail = [' ', '#', '$', '%', '^', '&', '*', '(', ')', '=', '~', '<', '>', ',', '/', '?', ';', ':', '"', '{', '}', '[', ']'];

            if (newEmail.Any(m => wrongElementsEmail.Contains(m)))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ValidationMessages.FormatWrong);
                Console.ResetColor();
                goto Email;
            }

            //change student group
            Console.WriteLine($"Student group: {student.Group.Name}");
            Console.WriteLine("You can see our groups here:");
            
            var groups = _groupService.GetAll();

            foreach (var item in groups)
            {
                Console.WriteLine($"{item.Id}:{item.Name}, {item.Room}: {item.Teacher}");
            }

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Enter new student group (you also can required here):");
            Console.ResetColor();
            NewGroup: string newGroup = Console.ReadLine();

            Group group;

            if (string.IsNullOrWhiteSpace(newGroup))
            {
                group = student.Group;
            }

            if(int.TryParse(newGroup, out int wrongtGroup))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ValidationMessages.FormatWrong);
                Console.ResetColor();
                goto NewGroup;
            }
            else
            {
                string input = newGroup.ToLower().Trim().Replace(" ", "");

                group = _groupService.GetAll().Where(m => m.Name.ToLower().Trim().Replace(" ", "") == input).FirstOrDefault();

                if (group == null)
                {
                    Console.WriteLine("Group not found.");
                    goto NewGroup;
                }
            }

            _studentService.Update(id, newName, newSurname, newAge, newEmail, group);
            Console.WriteLine(ValidationMessages.Success);
        }
    
    }
}
