using MenuSphere.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace MenuSphere.Infrastructure.Repository
{
    public class TableRepository:GenericRepository<Table>
    {
        public TableRepository(MenuSphereDbContext context):base(context)
        {
            
        }
    }
}
