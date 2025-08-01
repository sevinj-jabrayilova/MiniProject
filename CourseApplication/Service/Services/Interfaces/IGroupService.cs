using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Services.Interfaces
{
    public interface IGroupService
    {
        void Create(Group group);
        IEnumerable<Group> GetAll();
        Group GetById(int id);
        void Update(int id, string name, string teacher, string room);
        void Delete(int id);
        IEnumerable<Group> GetAllGroupsByTeacher(string teacher);
        IEnumerable<Group> GetAllGroupsByRoom(string room);

    }
}
