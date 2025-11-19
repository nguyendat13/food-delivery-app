using food_delivery_api.DTOs.Food;

namespace food_delivery_api.DTOs.OrderDetail
{
    public class OrderDetailDTO
    {
        public int OrderDetailId { get; set; }
        public FoodDTO Food { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public string? Notes { get; set; }
    }
}
