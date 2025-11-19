namespace food_delivery_api.DTOs.Restaurant
{
    public class CreateRestaurantDTO
    {
        public int OwnerId { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string? ImageUrl { get; set; }
        public decimal? DeliveryFee { get; set; }
    }
}
