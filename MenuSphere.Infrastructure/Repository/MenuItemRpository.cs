using MenuSphere.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace MenuSphere.Infrastructure.Repository
{
    public class MenuItemRpository:GenericRepository<MenuItem>
    {
        public MenuItemRpository(MenuSphereDbContext context):base(context)
        {
            
        }
    }
}
