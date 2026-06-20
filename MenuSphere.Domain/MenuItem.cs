using System;
using System.Collections.Generic;
using System.Text;

namespace MenuSphere.Domain
{
    public class MenuItem
    {
        public MenuItem()
        {
            Id = new Guid();
        }
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public decimal Price { get; set; }

        public string ImageUrl { get; set; }

        public bool IsAvailable { get; set; }

        // FK
        public Guid CategoryId { get; set; }

        // Navigation
        public Category Category { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; }
    }
}
