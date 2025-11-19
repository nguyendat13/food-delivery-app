using food_delivery_api.DTOs.OrderDetail;

namespace food_delivery_api.DTOs.Order
{
    public class CreateOrderDTO
    {
        public int CustomerId { get; set; }
        public int RestaurantId { get; set; }
        public string DeliveryAddress { get; set; }
        public string PaymentMethod { get; set; }
        public List<CreateOrderDetailDTO> OrderDetails { get; set; }
    }
}
