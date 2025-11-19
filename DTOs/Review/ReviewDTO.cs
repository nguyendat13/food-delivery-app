using food_delivery_api.DTOs.Food;
using food_delivery_api.DTOs.Order;
using food_delivery_api.DTOs.Restaurant;
using food_delivery_api.DTOs.User;

namespace food_delivery_api.DTOs.Review
{
    public class ReviewDTO
    {
        public int ReviewId { get; set; }
        public UserDTO User { get; set; }
        public OrderDTO Order { get; set; }
        public RestaurantDTO? Restaurant { get; set; }
        public FoodDTO? Food { get; set; }
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; }

    }
}
