using System.ComponentModel.DataAnnotations;

namespace food_delivery_api.Models
{
    public class Food
    {
        [Key]
        public int FoodId { get; set; }
        public int RestaurantId { get; set; }
        public int CategoryId { get; set; }

        [Required]
        public string Name { get; set; }

        public string? Description { get; set; }

        [Required]
        public decimal Price { get; set; }

        public string? ImageUrl { get; set; }
        public bool IsAvailable { get; set; } = true;
        public decimal Rating { get; set; } = 0;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public Restaurant Restaurant { get; set; }
        public Category Category { get; set; }
        // Thêm các collection navigation
        public ICollection<OrderDetail> OrderDetails { get; set; }
        public ICollection<Cart> Carts { get; set; }
        public ICollection<Review> Reviews { get; set; }
    }
}
