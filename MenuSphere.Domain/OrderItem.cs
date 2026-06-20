using System;
using System.Collections.Generic;
using System.Text;

namespace MenuSphere.Domain
{
    public class OrderItem
    {
        public OrderItem()
        {
            Id = new Guid();
        }
        public Guid Id { get; set; }

        public int Quantity { get; set; }

        public decimal Price { get; set; }

        // FK Order
        public Guid OrderId { get; set; }

        public Order Order { get; set; }

        // FK MenuItem
        public Guid MenuItemId { get; set; }

        public MenuItem MenuItem { get; set; }
    }
}
