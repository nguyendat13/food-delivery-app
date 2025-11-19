namespace food_delivery_api.DTOs.OrderDetail
{
    public class CreateOrderDetailDTO
    {
        public int FoodId { get; set; }
        public int Quantity { get; set; }
        public string? Notes { get; set; }
    }
}
