using Domain.Models;
using Repository.Data;
using Repository.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repositories
{
    public class BaseRepository<T> : IBaseRepository<T> where T : BaseEntity
    {
        public void Create(T data)
        {
            AppDbContext<T>.datas.Add(data);
        }

        public void Delete(int id)
        {
            var isCorrectId = AppDbContext<T>.datas.FirstOrDefault(m => m.Id == id);
            if (isCorrectId == null)
            {
                throw new Exception("NotFound");
            }
        }

        public T GetById(int id)
        {
            return AppDbContext<T>.datas.FirstOrDefault(m => m.Id == id) ?? throw new Exception("NotFound");
        }

        public void Update(T data)
        {
            throw new NotImplementedException();
        }
    }
}
