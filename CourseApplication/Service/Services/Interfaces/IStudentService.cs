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
        void Update(Student student);
        Student GetById(int id);
        void Delete(Student student);
        IEnumerable<Student> GetStudentsByGroupId(int id);
        IEnumerable<Student> GetStudentsByGroupName(string groupName);
        IEnumerable<Student> GetStudentsByNameOrSurname(string fullName);
        //sorus: full name butov daxil edilsin yoxsa name ayri istesin surname ayri ?
        IEnumerable<Student> GetAllStudents();
    }
}
