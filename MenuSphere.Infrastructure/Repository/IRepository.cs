using System;
using System.Collections.Generic;
using System.Text;

namespace MenuSphere.Infrastructure.Repository
{
    public interface IRepository<T>
    {
        T? Get(Guid id);
        T Add(T entity);
        T Update(T entity);
        IEnumerable<T> GetAll();
        void Delete(T entity);
        void SaveChanges(); 
    }
}
