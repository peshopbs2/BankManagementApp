using BankManagementApp.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankManagementApp.Business.Repositories
{
    public class Repository<T> : IRepository<T>
        where T : BaseEntity
    {
        private List<T> data = new List<T>();
        public T Add(T entity)
        {
            entity.Id = Guid.NewGuid();
            data.Add(entity);
            return entity;
        }

        public List<T> Filter(Func<T, bool> predicate)
        {
            return data
                .Where(predicate)
                .ToList();
        }

        public List<T> GetAll()
        {
            return data;
        }

        public T? GetById(Guid id)
        {
            return data
                .Where(item => item.Id == id)
                .FirstOrDefault();
        }

        public T Remove(T entity)
        {
            data.Remove(entity);
            return entity;
        }

        public T? RemoveById(Guid id)
        {
            T? item = data.Where(item => item.Id == id)
                .FirstOrDefault();

            if(item != null)
            {
                data.Remove(item);
                return item;
            }
            else
            {
                return null;
            }
        }

        public T? Update(T entity)
        {
            T? item = data.Where(item => item.Id == entity.Id)
                .FirstOrDefault();
            if (item != null) {
                int index = data.IndexOf(item);
                data[index] = entity;
                return entity;
            }
            else
            {
                return null;
            }
        }
    }
}
