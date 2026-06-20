using System;
using System.Collections.Generic;
using System.Text;

namespace MenuSphere.Domain
{
    public class Table
    {
        public Table()
        {
            Id = new Guid();
        }
        public Guid Id { get; set; }

        public int TableNumber { get; set; }

        public int Capacity { get; set; }

        public bool IsOccupied { get; set; }

        public ICollection<Order> Orders { get; set; }
    }
}
