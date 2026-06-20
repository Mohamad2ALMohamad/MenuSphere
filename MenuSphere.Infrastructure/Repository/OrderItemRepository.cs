using MenuSphere.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace MenuSphere.Infrastructure.Repository
{
    public class OrderItemRepository:GenericRepository<OrderItem>
    {
        public OrderItemRepository(MenuSphereDbContext context):base(context)
        {
            
        }
    }
}
