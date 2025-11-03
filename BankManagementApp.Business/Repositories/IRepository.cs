using BankManagementApp.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankManagementApp.Business.Repositories
{
    public interface IRepository<T>
        where T : BaseEntity
    {
        T? GetById(Guid id);
        List<T> GetAll();
        List<T> Filter(Func<T, bool> predicate);
        T Add(T entity);
        T? Update(T entity);
        T Remove(T entity);
        T? RemoveById(Guid id);
    }
}
