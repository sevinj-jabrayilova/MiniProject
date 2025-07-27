using Domain.Models;
using Service.Services;
using Service.Services.Helpers.Constants;
using Service.Services.Helpers.Exceptions;
using Service.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

            if (decimal.TryParse(teacher, out decimal teachernum))
            {
                Console.WriteLine(ValidationMessages.FormatWrong);
                goto Teacher;
            }

            Console.WriteLine("Enter room:");
            Room: string room = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(room))
            {
                Console.WriteLine(ValidationMessages.Required);
                goto Room;
            }

            _groupService.Create(new Group
            {
                Name = name,
                Teacher = teacher,
                Room = room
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
    }
}
