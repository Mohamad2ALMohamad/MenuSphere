using MenuSphere.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace MenuSphere.Infrastructure.Repository
{
    public class UserRepository :GenericRepository<User>
    {
        public UserRepository(MenuSphereDbContext context):base(context)
        {
            
        }
    }
}
