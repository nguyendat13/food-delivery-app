using food_delivery_api.DTOs.Food;
using food_delivery_api.DTOs.User;

namespace food_delivery_api.DTOs.Cart
{
    public class CartDTO
    {
        public int CartId { get; set; }
        public UserDTO User { get; set; }
        public FoodDTO Food { get; set; }
        public int Quantity { get; set; }
    }
}
