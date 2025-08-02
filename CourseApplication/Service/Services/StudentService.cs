using Domain.Models;
using Repository.Data;
using Repository.Repositories;
using Repository.Repositories.Interfaces;
using Service.Services.Helpers.Exceptions;
using Service.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepo;
        private static int _id = 0;
        public StudentService()
        {
            _studentRepo = new StudentRepository();
        }
        public void Create(Student student)
        {
            _id++;
            student.Id = _id;
            _studentRepo.Create(student);
        }

        public void Delete(int id)
        {
            var data = _studentRepo.GetById(id);
            if (data == null)
            {
                throw new NotFoundExceptions("Data not found");
            }
            else
            {
                _studentRepo.Delete(data);
            }
        }

        public IEnumerable<Student> GetAllStudents()
        {
            return AppDbContext<Student>.datas;
        }

        public Student GetById(int id)
        {
           return _studentRepo.GetById(id) ?? throw new NotFoundExceptions("NotFound");
        }

        public IEnumerable<Student> GetStudentsByGroupId(int id)
        {
            return AppDbContext<Student>.datas.Where(m => m.Group.Id == id) /*?? throw new NotFoundExceptions("NotFound")*/;
        }

        public IEnumerable<Student> GetStudentsByGroupName(string groupName)
        {
            return AppDbContext<Student>.datas.Where(m => m.Group.Name.ToLower().Trim().Replace(" ", "") == groupName.ToLower().Trim().Replace(" ", "")).ToList() /*?? throw new NotFoundExceptions("NotFound")*/;
        }

        public IEnumerable<Student> GetStudentsByNameOrSurname(string fullName)
        {
        //    fullName = fullName.ToLower().Replace(" ", "").Trim();
        //    return AppDbContext<Student>.datas.Where(m => m.Name.Trim().ToLower().Replace(" ", "").Contains(fullName) == fullName 
        //    || m.Surname.Trim().ToLower().Replace(" ", "").Contains(fullName) == fullName).ToList() /*?? throw new NotFoundExceptions("NotFound")*/;


            fullName = fullName.ToLower().Replace(" ", "").Trim();

            return AppDbContext<Student>.datas

                .Where(m =>
            (m.Name.Trim().ToLower().Replace(" ", "").Contains(fullName)) ||
            (m.Surname.Trim().ToLower().Replace(" ", "").Contains(fullName)) ||
            (m.Name.Trim().ToLower().Replace(" ", "") + m.Surname.Trim().ToLower().Replace(" ", "") == fullName)).ToList();

        }

        public void Update(int id, string name, string surname, int age, string email, Group group)
        {
            var existingGroup = _studentRepo.GetById(id);
            if (existingGroup == null)
            {
                throw new NotFoundExceptions("NotFound");
            }


            var updatedStudent = new Student
            {
                Id = id,
                Name = name.Trim(),
                Surname = surname.Trim(),
                Age = age,
                Email = email.Trim(),
                Group = group,
            };

            _studentRepo.Update(updatedStudent);
        }
    }
}
