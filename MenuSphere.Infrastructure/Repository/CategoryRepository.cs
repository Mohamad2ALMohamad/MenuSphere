using MenuSphere.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace MenuSphere.Infrastructure.Repository
{
    public class CategoryRepository:GenericRepository<Category>
    {
        public CategoryRepository(MenuSphereDbContext context):base(context)
        {
            
        }
    }
}
