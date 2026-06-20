using System.ComponentModel.DataAnnotations;

namespace MenuSphere.Domain
{
    public class User
    {
        public User()
        {
            Id = new Guid();

        }
        public Guid Id { get; set; }

        public string FullName { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        [DataType(DataType.Password)]
        public string PasswordHash { get; set; }

        public string Role { get; set; } // Admin, Cashier

        public ICollection<Order> Orders { get; set; }
    }
}
