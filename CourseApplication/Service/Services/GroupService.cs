using Domain.Models;
using Repository.Data;
using Repository.Repositories;
using Repository.Repositories.Interfaces;
using Service.Services.Helpers.Exceptions;
using Service.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Group = Domain.Models.Group;



namespace Service.Services
{
    public class GroupService : IGroupService
    {
        private readonly IGroupRepository _grouprepository;
        private static int _id = 0;

        public GroupService()
        {
            _grouprepository = new GroupRepository();
        }

        public void Create(Group group)
        {
            group.Name = group.Name?.Trim().ToUpper();

            var pattern = @"^[A-Z]{2}[0-9]{3}$";

            if (!Regex.IsMatch(group.Name, pattern))
            {
                throw new ArgumentException("Group name format is incorrect. Example: AB123 (2 letters + 3 digits)");
            }

            _id ++;
            group.Id = _id;
            _grouprepository.Create(group);
        }

        public Group GetById(int id) 
        {
            return _grouprepository.GetById(id) ?? throw new NotFoundExceptions("NotFound");
        }
        public IEnumerable<Group> GetAllGroupsByRoom(string room)
        {
            return AppDbContext<Group>.datas.Where(m => m.Room == room).ToArray();
        }

        public IEnumerable<Group> GetAllGroupsByTeacher(string teacher)
        {
            teacher = teacher.ToLower().Trim().Replace(" ", "");
            return AppDbContext<Group>.datas.Where(m => m.Teacher == teacher).ToArray();
        }

        public void Update(int id, string name, string teacher, string room)
        {
            var existingGroup = _grouprepository.GetById(id);
            if (existingGroup == null)
            {
                throw new NotFoundExceptions("NotFound");
            }


            var updatedGroup = new Group
            {
                Id = id,
                Name = name.Trim(),
                Teacher = teacher.Trim(),
                Room = room.Trim()
            };

            _grouprepository.Update(updatedGroup);
        }


        public void Delete(int id)
        {
            var data = _grouprepository.GetById(id);
            if (data == null)
            {
                throw new NotFoundExceptions("NotFound");
            }
            else
            {
                _grouprepository.Delete(data);
            }
        }

        public IEnumerable<Group> GetAll()
        {
            return AppDbContext<Group>.datas;
        }
    }
}
