using System;
using System.Collections.Generic;
using System.Text;

namespace MenuSphere.Infrastructure.Repository
{
    public class GenericRepository<T> : IRepository<T> where T : class
    {
        private readonly MenuSphereDbContext _context;
        public GenericRepository(MenuSphereDbContext context)
        {
            _context= context;
        }
        public T Add(T entity)
        {
           var addedEntity = _context.Add(entity).Entity;
           
            return addedEntity;
        }

        public void Delete(T entity)
        {
            _context.Remove(entity);
        }

        public T? Get(Guid id)
        {
            return _context.Find<T>(id);    
        }

        public IEnumerable<T> GetAll()
        {
           var list= _context.Set<T>().ToList();
            return list;
        }

        public void SaveChanges()
        {
           _context.SaveChanges();
        }

        public T Update(T entity)
        {
           var updatedEntity = _context.Update(entity).Entity;
            return updatedEntity;
        }
    }
}
