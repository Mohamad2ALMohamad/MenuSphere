using System;
using System.Collections.Generic;
using System.Text;

namespace MenuSphere.Domain
{
    public class Category
    {
        public Category()
        {
            Id = new Guid();
        }
        public Guid Id { get; set; }

        public string Name { get; set; }

        public ICollection<MenuItem> MenuItems { get; set; }
    }
}
