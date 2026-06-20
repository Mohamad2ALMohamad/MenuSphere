using System;
using System.Collections.Generic;
using System.Text;

namespace MenuSphere.Domain
{
    public class Order
    {
        public Order()
        {
            Id = new Guid();
            CreatedAt = DateTime.UtcNow;
        }
        public Guid Id { get; set; }

        public DateTime CreatedAt { get; set; }

        public decimal TotalPrice { get; set; }

        public string Status { get; set; }
        // Pending - Preparing - Ready - Delivered

        // FK Table
        public Guid TableId { get; set; }

        public Table Table { get; set; }

        // FK User
        public Guid UserId { get; set; }

        public User User { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; }
    }
}
