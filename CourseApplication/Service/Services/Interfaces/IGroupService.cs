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
        Group GetById(int id);
        Group[] GetAllGroupsByTeacher(string teacher);
        Group[] GetAllGroupsByRoom(string room);

    }
}
