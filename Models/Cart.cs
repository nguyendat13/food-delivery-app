using System.ComponentModel.DataAnnotations;

namespace food_delivery_api.Models
{
    public class Cart
    {
        [Key]
        public int CartId { get; set; }
        public int UserId { get; set; }
        public int FoodId { get; set; }
        public int Quantity { get; set; } = 1;
        public DateTime AddedAt { get; set; } = DateTime.Now;

        public User User { get; set; }
        public Food Food { get; set; }
    }
}
