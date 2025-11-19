using food_delivery_api.DTOs.Order;

namespace food_delivery_api.Services.OrderService
{
    public interface IOrderService
    {
        Task<List<OrderDTO>> GetAllOrdersAsync();
        Task<OrderDTO> GetOrderByIdAsync(int orderId);
        Task<OrderDTO> CreateOrderAsync(CreateOrderDTO dto);
        Task<bool> UpdateOrderStatusAsync(int orderId, string status);
        Task<bool> AssignDriverAsync(int orderId, int driverId);
        Task<bool> DeleteOrderAsync(int orderId);

        Task<List<OrderDTO>> GetOrdersByUserAsync(int userId);
        Task<List<OrderDTO>> GetOrdersByRestaurantAsync(int restaurantId);
    }
}
