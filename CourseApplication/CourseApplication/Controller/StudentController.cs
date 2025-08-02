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
                Console.WriteLine("Not found any student");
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
                Console.WriteLine("Sorry but we have any groups");
                return;
            }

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
            
            if(age > 50 || age < 16)
            {
                Console.WriteLine("we can not accept this student");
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

            if (email.Any(m => wrongElementsEmail.Contains(m)))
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
        }

        public void DeleteStudent()
        {
            var datas = _studentService.GetAllStudents();

            if(datas.Count() == 0)
            {
                Console.WriteLine("Sorry but we have no students");
                return;
            }

            GetAllStudents();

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
            var datas = _studentService.GetAllStudents();

            if (datas.Count() == 0)
            {
                Console.WriteLine("Sorry but we have no students");
                return;
            }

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
            var datas = _studentService.GetAllStudents();

            if (datas.Count() == 0)
            {
                Console.WriteLine("Sorry but we have no students");
                return;
            }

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
            var datas = _studentService.GetAllStudents();

            if (datas.Count() == 0)
            {
                Console.WriteLine("Sorry but we have no groups");
                return;
            }

            _groupService.GetAll();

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
                        //studentim yoxdu bu id li qrupda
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

        public void UpdateStudent()
        {
            var datas = _studentService.GetAllStudents();

            if (datas.Count() == 0)
            {
                Console.WriteLine("Sorry but we have no students");
                return;
            }

           // bunu yazmaq mentiqlidi yoxsa ele try catch - in icinde id onsuz tapilmayanda NotFound cixir, nece yazim

            CorrectId: Console.WriteLine("Please, enter student id which you want to change:");
            GetAllStudents();

            int id;
            Student student;

            while (true)
            {
                string idStr = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(idStr))
                {
                    Console.WriteLine(ValidationMessages.Required);
                    continue;
                }

                if (!int.TryParse(idStr, out id))
                {
                    Console.WriteLine(ValidationMessages.FormatWrong);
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
                    Console.WriteLine(ValidationMessages.FormatWrong);
                    goto Name;
                }
            }

            char[] wrongElementsName = [' ', '!', '@', '#', '$', '%', '^', '&', '*', '(', ')', '-', '_', '=', '+', '~', '~', '<', '>', ',', '.', '/', '?', ';', ':', '"', '{', '}', '[', ']', '"'];
            if (newName.Any(m => wrongElementsName.Contains(m)))
            {
                Console.WriteLine(ValidationMessages.FormatWrong);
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
                    Console.WriteLine(ValidationMessages.FormatWrong);
                    goto Surname;
                }
            }

            char[] wrongElementsSurname = [' ', '!', '@', '#', '$', '%', '^', '&', '*', '(', ')', '-', '_', '=', '+', '~', '~', '<', '>', ',', '.', '/', '?', ';', ':', '"', '{', '}', '[', ']', '"'];
            if (newSurname.Any(m => wrongElementsSurname.Contains(m)))
            {
                Console.WriteLine(ValidationMessages.FormatWrong);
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
                Console.WriteLine(ValidationMessages.FormatWrong);
                goto Age;
            }

            if(newAge > 50 || newAge < 16)
            {
                Console.WriteLine("We can not accept this age student");
                return;
            }

            
            //cahnge student email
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
                Console.WriteLine(ValidationMessages.FormatWrong);
                goto Email;
            }

            char[] wrongElementsEmail = [' ', '#', '$', '%', '^', '&', '*', '(', ')', '=', '~', '<', '>', ',', '/', '?', ';', ':', '"', '{', '}', '[', ']'];

            if (newEmail.Any(m => wrongElementsEmail.Contains(m)))
            {
                Console.WriteLine(ValidationMessages.FormatWrong);
                goto Email;
            }

            //change student group
            Console.WriteLine($"Student group: {student.Group.Id}: {student.Group.Name}");
            Console.WriteLine("You can see our groups here:");
            
            var groups = _groupService.GetAll();

            foreach (var item in groups)
            {
                Console.WriteLine($"{item.Id}:{item.Name}, {item.Room}: {item.Teacher}");
            }

            Console.WriteLine("Enter new student group id (you also can required here):");
            NewGroup: string newGroup = Console.ReadLine();

            Group group;

            if (string.IsNullOrWhiteSpace(newGroup))
            {
                group = student.Group;
            }
            else if (int.TryParse(newGroup, out int rightGroup))
            {
                group = _groupService.GetById(rightGroup);
                

                if (group == null)
                {
                    Console.WriteLine("Group not found.");
                    return;
                }
            }
            else
            {
                
                Console.WriteLine(ValidationMessages.FormatWrong);
                goto NewGroup;
            }

            Console.WriteLine(ValidationMessages.Success);
        }
    
    }
}
