using Domain.Models;
using Repository.Data;
using Repository.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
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

        public void Delete(T data)
        {
            AppDbContext<T>.datas.Remove(data);
        }

        public T GetById(int id)
        {
            return AppDbContext<T>.datas.FirstOrDefault(m => m.Id == id);
        }

        public void Update(T data)
        {
            var existing = GetById(data.Id);
            if (existing == null) return;

            PropertyInfo[] properties = typeof(T).GetProperties();
            foreach (var prop in properties)
            {
                if (prop.Name == "Id") continue;

                var newValue = prop.GetValue(data);
                prop.SetValue(existing, newValue);
            }
        }
    }
}
