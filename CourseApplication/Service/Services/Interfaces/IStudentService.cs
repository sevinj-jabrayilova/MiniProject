using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Services.Interfaces
{
    public interface IStudentService
    {
        void Create(Student student);
        void Update(int id, string name, string surname, int age, string email, Group group);
        Student GetById(int id);
        void Delete(int id);
        IEnumerable<Student> GetStudentsByGroupId(int id);
        IEnumerable<Student> GetStudentsByGroupName(string groupName);
        IEnumerable<Student> GetStudentsByNameOrSurname(string fullName);
        IEnumerable<Student> GetAllStudents();
    }
}
