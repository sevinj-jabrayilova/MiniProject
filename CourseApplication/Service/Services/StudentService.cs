using Domain.Models;
using Repository.Data;
using Repository.Repositories.Interfaces;
using Service.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepo;
        private static int _id = 0;

        public void Create(Student student)
        {
            _id++;
            student.Id = _id;
            _studentRepo.Create(student);
        }

        public void Delete(Student student)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Student> GetAllStudents()
        {
            return AppDbContext<Student>.datas;
        }

        public Student GetById(int id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Student> GetStudentsByGroupId(int id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Student> GetStudentsByGroupName(string groupName)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Student> GetStudentsByNameOrSurname(string fullName)
        {
            throw new NotImplementedException();
        }

        public void Update(Student student)
        {
            throw new NotImplementedException();
        }
    }
}
