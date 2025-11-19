using food_delivery_api.DTOs.Category;
using food_delivery_api.DTOs.Restaurant;

namespace food_delivery_api.DTOs.Food
{
    public class FoodDTO
    {
        public int FoodId { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsAvailable { get; set; }
        public decimal Rating { get; set; }
        public int RestaurantId { get; set; }
        public string RestaurantName { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
    }
}
