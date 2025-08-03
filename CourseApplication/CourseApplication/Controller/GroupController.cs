using Domain.Models;
using Repository.Data;
using Service.Services;
using Service.Services.Helpers.Constants;
using Service.Services.Helpers.Exceptions;
using Service.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Group = Domain.Models.Group;

namespace CourseApplication.Controller
{
    public class GroupController
    {
        private readonly IGroupService _groupService;
        private readonly IStudentService _studentService;

        public GroupController()
        {
            _groupService = new GroupService();
            _studentService = new StudentService();
        }

        public void Create()
        {
            Console.WriteLine("Enter group name:");
            Name: string name = Console.ReadLine();
            Group group;

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine(ValidationMessages.Required);
                goto Name;
            }

            string normalizedName = name.ToLower().Trim().Replace(" ", "");

            bool exists = AppDbContext<Group>.datas.Any(m => m.Name.ToLower().Trim().Replace(" ", "") == normalizedName);

            if (exists)
            {
                Console.WriteLine("We have group with this name, please change group name");
                goto Name;
            }

            name = name.Trim();

            string teacherName;
            Console.WriteLine("Enter teacher name:");

            TeacherName: teacherName = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(teacherName))
                {
                    Console.WriteLine(ValidationMessages.Required);
                    goto TeacherName;
                }

                teacherName = teacherName.Trim();

                if (teacherName.Contains(" "))
                {
                    Console.WriteLine(ValidationMessages.FormatWrong);
                    goto TeacherName;
                }

                var teacherRegex = new Regex(@"[^a-zA-Z]"); 
                if (teacherRegex.IsMatch(teacherName))
                {
                    Console.WriteLine(ValidationMessages.FormatWrong);
                    goto TeacherName;
                }
            

            Console.WriteLine("Enter room:");
            Room: string room = Console.ReadLine();

            room = room.Trim();

            if (string.IsNullOrWhiteSpace(room))
            {
                Console.WriteLine(ValidationMessages.Required);
                goto Room;
            }

            group = new Group 
            {
                Name = name.Trim().ToUpper(),
                Teacher = teacherName.Trim(),
                Room = room.Trim()
            };

            _groupService.Create(group);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(ValidationMessages.Success);
            Console.ResetColor();


        }

        public void GetById()
        {
            var datas = _groupService.GetAll();
            if(datas.Count() ==  0)
            {
                Console.WriteLine("Sorry but we have no groups");
                return;
            }

            Console.WriteLine("Enter group id:");
            Id: string idstr = Console.ReadLine();
            try
            {
                bool isCorrect = int.TryParse(idstr, out int id);

                if (string.IsNullOrWhiteSpace(idstr))
                {
                    Console.WriteLine(ValidationMessages.Required);
                    goto Id;
                }

                if (isCorrect)
                {
                    var group = _groupService.GetById(id);
                    Console.WriteLine($"{group.Id}:{group.Name}, {group.Room}: {group.Teacher}");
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
                goto Id;
            }
        }

        public void Delete()
        {
            var datas = _groupService.GetAll();
            if(datas.Count() == 0)
            {
                Console.WriteLine("Sorry but we have no groups");
                return;
            }


            GetAll();
            Console.WriteLine("Enter group id:");
            Id: string idstr = Console.ReadLine();

            try
            {
                if (string.IsNullOrWhiteSpace(idstr))
                {
                    Console.WriteLine(ValidationMessages.Required);
                    goto Id;
                }

                if (int.TryParse(idstr, out int id))
                {
                    var group = _groupService.GetById(id);

                    var studentsInGroup = _studentService.GetAllStudents().Where(s => s.Group.Id == group.Id).ToList();

                    if (studentsInGroup.Count == 0)
                    {
                        _groupService.Delete(group.Id);
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine(ValidationMessages.Success);
                        Console.ResetColor();
                        return;
                    }

                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Please choose what do you want to do?");
                    Console.Write("1 - change students group, 2 - remove students: ");
                    Console.ResetColor();

                Options: string choose = Console.ReadLine();
                    if(choose == "1")
                    {
                        var otherGroups = datas.Where(m => m.Id != group.Id).ToList();
                        if (otherGroups.Count == 0)
                        {
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine("We have not other groups, you can not change students group");
                            Console.ResetColor();
                            return;
                        }

                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("Select new group to move students to: ");
                        Console.ResetColor();
                        foreach (var item in otherGroups)
                        {
                            Console.WriteLine($"{item.Id}: {item.Name}, {item.Teacher}, Room: {item.Room}");
                        }

                        GetNewGroupId: string newGroupIdStr = Console.ReadLine();

                        if (!int.TryParse(newGroupIdStr, out int newGroupId))
                        {
                            Console.WriteLine(ValidationMessages.FormatWrong);
                            goto GetNewGroupId;
                        }

                        var newGroup = _groupService.GetById(newGroupId);

                        if (newGroup == null || newGroup.Id == group.Id)
                        {
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine("Please enter right group");
                            Console.ResetColor();
                            goto GetNewGroupId;
                        }

                        foreach(var student in studentsInGroup)
                        {
                            student.Group = newGroup;
                        }

                        _groupService.Delete(id);
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine(ValidationMessages.Success);
                        Console.ResetColor();
                    }
                    else if (choose == "2")
                    {
                        foreach (var student in studentsInGroup)
                        {
                            _studentService.Delete(student.Id);
                        }

                        _groupService.Delete(id);
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine(ValidationMessages.Success);
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("Please choose right option");
                        Console.ResetColor();
                        goto Options;
                    }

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

        public void GetAll()
        {
            var group = _groupService.GetAll();

            if(group.Count() == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Sorry but we have no groups");
                Console.ResetColor();
                return;
            }

            foreach (var item in group)
            {
                Console.WriteLine($"{item.Id}:{item.Name}, {item.Room}: {item.Teacher}");
            }
        }

        public void GetAllGroupsByRoom()
        {
            var group = _groupService.GetAll();
            if( group.Count() == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("sorry but we have no groups");
                Console.ResetColor();
                return;
            }

            Console.WriteLine("Enter room:");
            Room: string room = Console.ReadLine();

            var groups = _groupService.GetAllGroupsByRoom(room);

            if (string.IsNullOrWhiteSpace(room))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ValidationMessages.Required);
                Console.ResetColor();
                goto Room;
            }

            try
            {
                if (groups.Count() == 0)
                {
                    throw new NotFoundExceptions("NotFound");
                    
                }
            }
            catch (NotFoundExceptions ex)
            {
                Console.WriteLine(ex.Message);
            }

            if (groups != null)
            {
                foreach (var item in groups)
                {
                    Console.WriteLine($"In {item.Room} studying groups:");
                    Console.WriteLine($"{item.Id}:{item.Name}: {item.Teacher}");
                }
            }   
        }

        public void GetAllGroupsByTeacher()
        {
            var datas = _groupService.GetAll();
            if (datas.Count() == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Sorry but we have no groups");
                Console.ResetColor();
                return;
            }

            Console.WriteLine("Enter teacher:");
            Teacher: string teacherCheck = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(teacherCheck))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ValidationMessages.Required);
                Console.ResetColor();
                goto Teacher;
            }

            for (int i = 0; i < teacherCheck.Length; i++)
            {
                if (teacherCheck[i] >= '0' && teacherCheck[i] <= '9')
                {
                    Console.WriteLine(ValidationMessages.FormatWrong);
                    goto Teacher;
                }
            }

            if(int.TryParse(teacherCheck, out int teacher))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ValidationMessages.FormatWrong);
                Console.ResetColor();
                goto Teacher;
            }

            var groups = _groupService.GetAllGroupsByTeacher(teacherCheck);

            foreach (var item in groups)
            {
                Console.WriteLine($"{item.Id}:{item.Name}, {item.Room}: {item.Teacher}");
            }

            try
            {
                if(groups.Count() == 0)
                {
                    throw new NotFoundExceptions("NotFound");
                }
            }
            catch (NotFoundExceptions ex)
            {
                Console.WriteLine(ex.Message);
            }

        }
        public void Update()
        {
            var datas = _groupService.GetAll();

            if (datas.Count() == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Sorry but we have no groups");
                Console.ResetColor();
                return;
            }

            Console.ForegroundColor = ConsoleColor.Yellow;
        CorrectId: Console.WriteLine("Please, enter group id which you want to change:");
            Console.ResetColor();
            
            GetAll();

            int id;
            Domain.Models.Group group;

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
                    group = _groupService.GetById(id);
                    break;
                }
                catch (NotFoundExceptions ex)
                {
                    Console.WriteLine(ex.Message);
                    goto CorrectId;
                }
            }

            // change group name
            Console.WriteLine($"Group name: {group.Name}");
            Console.Write("Enter new name (you also can required here):");
            NewName: string newName = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(newName))
            {
                newName = group.Name;
            }
            else
            {

                string normalizedName = newName.ToLower().Trim().Replace(" ", "");

                bool exists = AppDbContext<Group>.datas.Any(m => m.Name.ToLower().Trim().Replace(" ", "") == normalizedName);

                if (exists)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("We have group with this name, please change group name");
                    Console.ResetColor();
                    goto NewName;
                }
            }



                // change group teacher
                Console.WriteLine($"Group teacher: {group.Teacher}");
            Console.Write("Enter new teacher (you also can required here): ");
            NewTeacher: string newTeacher = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(newTeacher))
            {
                newTeacher = group.Teacher;
            }

                for (int i = 0; newTeacher.Length > i; i++)
                {
                    if (newTeacher[i] >= '0' && newTeacher[i] <= '9')
                    {
                        Console.WriteLine(ValidationMessages.FormatWrong);
                        goto NewTeacher;
                    }
                }

            char[] wrongElementsTeacher = [' ', '!', '@', '#', '$', '%', '^', '&','*', '(', ')', '-', '_', '=', '+', '~', '~', '<', '>', ',', '.', '/', '?', ';', ':', '"', '{', '}', '[', ']', '"'];
            if (newTeacher.Any(m => wrongElementsTeacher.Contains(m)))
            {
                Console.WriteLine(ValidationMessages.FormatWrong);
                goto NewTeacher;
            }

            // change group room
            Console.WriteLine($"Group room: {group.Room}");
            Console.Write("Enter new room (you also can required here): ");
            string newRoom = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(newRoom))
            {
                newRoom = group.Room;
            }

            _groupService.Update(id, newName, newTeacher, newRoom);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(ValidationMessages.Success);
            Console.ResetColor();
        }


    }
}
