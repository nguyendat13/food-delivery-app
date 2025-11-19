using System.ComponentModel.DataAnnotations;

namespace food_delivery_api.Models
{
    public class Restaurant
    {
        [Key]
        public int RestaurantId { get; set; }
        public int OwnerId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        public string? Description { get; set; }

        [Required]
        public string Address { get; set; }

        [Required]
        public string Phone { get; set; }

        public string? ImageUrl { get; set; }
        public decimal Rating { get; set; } = 0;
        public int DeliveryTime { get; set; } = 30;
        public decimal DeliveryFee { get; set; } = 0;
        public bool IsOpen { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public User Owner { get; set; }
        // Thêm các collection navigation
        public ICollection<Food> Foods { get; set; }
        public ICollection<Order> Orders { get; set; }
        public ICollection<Review> Reviews { get; set; }
    }
}
