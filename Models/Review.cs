using System.ComponentModel.DataAnnotations;

namespace food_delivery_api.Models
{
    public class Review
    {
        [Key]
        public int ReviewId { get; set; }
        public int OrderId { get; set; }
        public int UserId { get; set; }
        public int? RestaurantId { get; set; }
        public int? FoodId { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; }

        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public Order Order { get; set; }
        public User User { get; set; }
        public Restaurant? Restaurant { get; set; }
        public Food? Food { get; set; }
    }
}
