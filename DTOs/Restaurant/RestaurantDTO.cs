using food_delivery_api.DTOs.User;

namespace food_delivery_api.DTOs.Restaurant
{
    public class RestaurantDTO
    {
        public int RestaurantId { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string? ImageUrl { get; set; }
        public decimal Rating { get; set; }
        public int DeliveryTime { get; set; }
        public decimal DeliveryFee { get; set; }
        public bool IsOpen { get; set; }
        public UserDTO Owner { get; set; }
    }
}
