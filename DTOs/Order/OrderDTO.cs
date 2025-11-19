using food_delivery_api.DTOs.OrderDetail;
using food_delivery_api.DTOs.Restaurant;
using food_delivery_api.DTOs.User;

namespace food_delivery_api.DTOs.Order
{
    public class OrderDTO
    {
        public int OrderId { get; set; }
        public UserDTO Customer { get; set; }
        public RestaurantDTO Restaurant { get; set; }
        public UserDTO? Driver { get; set; }
        public string DeliveryAddress { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal DeliveryFee { get; set; }
        public string Status { get; set; }
        public string PaymentMethod { get; set; }
        public string PaymentStatus { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime? DeliveredAt { get; set; }
        public List<OrderDetailDTO> OrderDetails { get; set; }
    }
}
