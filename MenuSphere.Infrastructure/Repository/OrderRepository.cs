using MenuSphere.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace MenuSphere.Infrastructure.Repository
{
    public class OrderRepository:GenericRepository<Order>
    {
        public OrderRepository(MenuSphereDbContext context) : base(context)
        {
            
        }
    }
}
