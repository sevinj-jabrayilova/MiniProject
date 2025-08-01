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

            Console.WriteLine("Enter teacher:");
            Teacher: string teacher = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(teacher))
            {
                Console.WriteLine(ValidationMessages.Required);
                goto Teacher;
            }

            for (int i = 0; i < teacher.Length; i++)
            {
                if (teacher[i] >= '0' && teacher[i] <= '9')
                {
                    Console.WriteLine(ValidationMessages.FormatWrong);
                    goto Teacher;
                }
            }

            for (int i = 0; teacher.Length > i; i++)
            {
                if (teacher[i] == ' ')
                {
                    Console.WriteLine(ValidationMessages.FormatWrong);
                    goto Teacher;
                }
            }
            //sorus: bosluq(lar) qoyub ad yazanda amma adin ortasinda bosluq olmayanda FormatWrong verir. Ele elemek lazimdirki vermesin

            Console.WriteLine("Enter room:");
            Room: string room = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(room))
            {
                Console.WriteLine(ValidationMessages.Required);
                goto Room;
            }

            _groupService.Create(new Domain.Models.Group
            {
                Name = name.Trim(),
                Teacher = teacher.Trim(),
                Room = room.Trim()
            });
            Console.WriteLine(ValidationMessages.Success);

        }

        public void GetById()
        {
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

            foreach (var item in group)
            {
                Console.WriteLine($"{item.Id}:{item.Name}, {item.Room}: {item.Teacher}");
            }
        }

        public void GetAllGroupsByRoom()
        {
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

        //public void Update()
        //{
        //    Console.WriteLine("Please, Choose one group ID which you want to change:");
        //    GetAll();
        //    Id: string idstr = Console.ReadLine();
        //    if (string.IsNullOrWhiteSpace(idstr))
        //    {
        //        Console.WriteLine(ValidationMessages.Required);
        //        goto Id;
        //    }

        //    if(int.TryParse(idstr, out int id))
        //    {
        //        Console.WriteLine("Enter new group name:");
        //        string newName = Console.ReadLine();
        //        var group = _groupService.GetAll();

        //        if (string.IsNullOrWhiteSpace(newName))
        //        {
        //            foreach (var item in group)
        //            {
        //                Console.WriteLine($"group name is: {item.Name}");
        //            }
        //        }
        //        else
        //        {
        //            foreach (var item in group)
        //            {
        //                Console.WriteLine(item.Name == newName);
        //            }
        //        }

        //        Console.WriteLine("Enter new group teacher:");
        //        string newTeacher = Console.ReadLine();


        //        if (string.IsNullOrWhiteSpace(newTeacher))
        //        {
        //            foreach (var item in group)
        //            {
        //                Console.WriteLine($"group teacher is: {item.Teacher}");
        //            }
        //        }
        //        else
        //        {
        //            foreach (var item in group)
        //            {
        //                Console.WriteLine(item.Teacher == newTeacher);
        //            }
        //        }

        //        Console.WriteLine("Enter new group room:");
        //        string newRoom = Console.ReadLine();

        //        if (string.IsNullOrWhiteSpace(newRoom))
        //        {
        //            foreach (var item in group)
        //            {
        //                Console.WriteLine($"group teacher is: {item.Room}");
        //            }
        //        }
        //        else
        //        {
        //            foreach (var item in group)
        //            {
        //                Console.WriteLine(item.Teacher == newRoom);
        //            }
        //        }

        //        _groupService.Update(id,newName, newTeacher, newRoom);

        //    }
        //    else
        //    {
        //        Console.WriteLine(ValidationMessages.FormatWrong);
        //        goto Id;
        //    }

        //        //Console.WriteLine("Choose the group which you want to change:");
        //        //GetAll();
        //        //Console.WriteLine("Enter new group name:");
        //        //string newName = Console.ReadLine();
        //        //var group = _groupService.GetAll();

        //        //if (string.IsNullOrWhiteSpace(newName))
        //        //{
        //        //    foreach (var item in group)
        //        //    {
        //        //        Console.WriteLine($"group name is: {item.Name}");
        //        //    }
        //        //}
        //        //else
        //        //{
        //        //    foreach (var item in group)
        //        //    {
        //        //        Console.WriteLine(item.Name == newName);
        //        //    }
        //        //}

        //        //Console.WriteLine("Enter new group teacher:");
        //        //string newTeacher = Console.ReadLine();


        //        //if (string.IsNullOrWhiteSpace(newTeacher))
        //        //{
        //        //    foreach (var item in group)
        //        //    {
        //        //        Console.WriteLine($"group teacher is: {item.Teacher}");
        //        //    }
        //        //}
        //        //else
        //        //{
        //        //    foreach (var item in group)
        //        //    {
        //        //        Console.WriteLine(item.Teacher == newTeacher);
        //        //    }
        //        //}

        //        //Console.WriteLine("Enter new group room:");
        //        //string newRoom = Console.ReadLine();

        //        //if (string.IsNullOrWhiteSpace(newRoom))
        //        //{
        //        //    foreach (var item in group)
        //        //    {
        //        //        Console.WriteLine($"group teacher is: {item.Room}");
        //        //    }
        //        //}
        //        //else
        //        //{
        //        //    foreach (var item in group)
        //        //    {
        //        //        Console.WriteLine(item.Teacher == newRoom);
        //        //    }
        //        //}

        //        //_groupService.Update();
        //        //_groupService.Create(new Group
        //        //{
        //        //    Name = newName,
        //        //    Teacher = newTeacher,
        //        //    Room = newRoom
        //        //});
        //        Console.WriteLine(ValidationMessages.Success);
        //}



        public void Update()
        {
        CorrectId: Console.WriteLine("Please, enter group id which you want to change:");
            //sonsuza qeder davam edir, eger uygun id tapilmadisa. ele eleki eger hecbur elemet yoxdursa
            //desinki umumiyyetle group yoxdur hecne deyisenmeyessen.
            var groups = _groupService.GetAll();

            if (!groups.Any())
            {
                Console.WriteLine("Sorry but we have not groups");
                return; 
            }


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
                    //Console.WriteLine("Please enter a valid group id:");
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
