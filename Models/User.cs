using System.ComponentModel.DataAnnotations;

namespace food_delivery_api.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        [MaxLength(100)]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [Phone]
        public string Phone { get; set; }

        [Required]
        public string PasswordHash { get; set; }

  
        public string? Address { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
        public int RoleId { get; set; } = 3; // default Customer
        public Role Role { get; set; }

        // Thêm các collection navigation
        public ICollection<Cart> Carts { get; set; }
        public ICollection<Order> Orders { get; set; } // Orders của user là customer
        public ICollection<Order> DrivingOrders { get; set; } // Orders của user là driver
        public ICollection<Review> Reviews { get; set; }
    }
}
