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

        public GroupController()
        {
            _groupService = new GroupService();
        }

        public void Create()
        {
            Console.WriteLine("Enter group name:");
            Name: string name = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine(ValidationMessages.Required);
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

            _groupService.Create(new Domain.Models.Group
            {
                Name = name.Trim(),
                Teacher = teacherName.Trim(),
                Room = room.Trim()
            });
            Console.WriteLine(ValidationMessages.Success);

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

            Console.WriteLine("Enter group id:");
            GetAll();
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
                    _groupService.Delete(id);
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

        public void GetAll()
        {
            var group = _groupService.GetAll();

            if(group.Count() == 0)
            {
                Console.WriteLine("Sorry but we have no groups");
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
                Console.WriteLine("sorry but we have no groups");
                return;
            }

            Console.WriteLine("Enter room:");
            Room: string room = Console.ReadLine();

            var groups = _groupService.GetAllGroupsByRoom(room);

            if (string.IsNullOrWhiteSpace(room))
            {
                Console.WriteLine(ValidationMessages.Required);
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
                Console.WriteLine("Sorry but we have no groups");
                return;
            }

            Console.WriteLine("Enter teacher:");
            Teacher: string teacherCheck = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(teacherCheck))
            {
                Console.WriteLine(ValidationMessages.Required);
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
                Console.WriteLine(ValidationMessages.FormatWrong);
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
        CorrectId: Console.WriteLine("Please, enter group id which you want to change:");
            GetAll();

            int id;
            Domain.Models.Group group;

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
            string newName = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(newName))
            {
                newName = group.Name;
            }

            // change group teacher
            Console.WriteLine($"Group teacher: {group.Teacher}");
            Console.Write("Enter new teacher (you also can required here): ");
            string newTeacher = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(newTeacher))
            {
                newTeacher = group.Teacher;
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

            Console.WriteLine(ValidationMessages.Success);
        }


    }
}
