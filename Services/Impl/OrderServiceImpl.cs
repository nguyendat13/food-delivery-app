using food_delivery_api.Data;
using food_delivery_api.DTOs.Order;
using food_delivery_api.DTOs.OrderDetail;
using food_delivery_api.Models;
using Microsoft.EntityFrameworkCore;

namespace food_delivery_api.Services.OrderService
{
    public class OrderServiceImpl : IOrderService
    {
        private readonly ApplicationDbContext _context;

        public OrderServiceImpl(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<OrderDTO>> GetAllOrdersAsync()
        {
            var orders = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.Driver)
                .Include(o => o.Restaurant)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Food)
                .ToListAsync();

            return orders.Select(MapToDTO).ToList();
        }

        public async Task<OrderDTO> GetOrderByIdAsync(int orderId)
        {
            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.Driver)
                .Include(o => o.Restaurant)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Food)
                .FirstOrDefaultAsync(o => o.OrderId == orderId);

            if (order == null) return null;

            return MapToDTO(order);
        }

        public async Task<OrderDTO> CreateOrderAsync(CreateOrderDTO dto)
        {
            var restaurant = await _context.Restaurants.FindAsync(dto.RestaurantId);
            if (restaurant == null) throw new Exception("Nhà hàng không tồn tại");

            var order = new Order
            {
                CustomerId = dto.CustomerId,
                RestaurantId = dto.RestaurantId,
                DeliveryAddress = dto.DeliveryAddress,
                PaymentMethod = dto.PaymentMethod,
                PaymentStatus = "Unpaid",
                Status = "Pending",
                OrderDate = DateTime.UtcNow,
                DeliveryFee = restaurant.DeliveryFee,
                TotalAmount = 0,
                OrderDetails = new List<OrderDetail>()
            };

            foreach (var item in dto.OrderDetails)
            {
                var food = await _context.Foods.FindAsync(item.FoodId);
                if (food == null) throw new Exception("Món ăn không tồn tại");

                order.OrderDetails.Add(new OrderDetail
                {
                    FoodId = food.FoodId,
                    Quantity = item.Quantity,
                    Price = food.Price * item.Quantity,
                    Notes = item.Notes
                });

                order.TotalAmount += food.Price * item.Quantity;
            }

            order.TotalAmount += order.DeliveryFee;

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            return MapToDTO(order);
        }

        public async Task<bool> UpdateOrderStatusAsync(int orderId, string status)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order == null) return false;

            order.Status = status;
            if (status.ToLower() == "delivered") order.DeliveredAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> AssignDriverAsync(int orderId, int driverId)
        {
            var order = await _context.Orders.FindAsync(orderId);
            var driver = await _context.Users.FindAsync(driverId);

            if (order == null || driver == null) return false;

            order.DriverId = driverId;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteOrderAsync(int orderId)
        {
            var order = await _context.Orders
                .Include(o => o.OrderDetails)
                .FirstOrDefaultAsync(o => o.OrderId == orderId);

            if (order == null) return false;

            _context.OrderDetails.RemoveRange(order.OrderDetails);
            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<OrderDTO>> GetOrdersByUserAsync(int userId)
        {
            var orders = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.Driver)
                .Include(o => o.Restaurant)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Food)
                .Where(o => o.CustomerId == userId)
                .ToListAsync();

            return orders.Select(MapToDTO).ToList();
        }

        public async Task<List<OrderDTO>> GetOrdersByRestaurantAsync(int restaurantId)
        {
            var orders = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.Driver)
                .Include(o => o.Restaurant)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Food)
                .Where(o => o.RestaurantId == restaurantId)
                .ToListAsync();

            return orders.Select(MapToDTO).ToList();
        }

        // ---------------- Mapping ----------------
        private OrderDTO MapToDTO(Order order)
        {
            return new OrderDTO
            {
                OrderId = order.OrderId,
                Customer = new DTOs.User.UserDTO
                {
                    UserId = order.Customer.UserId,
                    FullName = order.Customer.FullName,
                    Email = order.Customer.Email,
                    Phone = order.Customer.Phone
                },
                Restaurant = new DTOs.Restaurant.RestaurantDTO
                {
                    RestaurantId = order.Restaurant.RestaurantId,
                    Name = order.Restaurant.Name,
                    Address = order.Restaurant.Address
                },
                Driver = order.Driver != null ? new DTOs.User.UserDTO
                {
                    UserId = order.Driver.UserId,
                    FullName = order.Driver.FullName,
                    Email = order.Driver.Email,
                    Phone = order.Driver.Phone
                } : null,
                DeliveryAddress = order.DeliveryAddress,
                TotalAmount = order.TotalAmount,
                DeliveryFee = order.DeliveryFee,
                Status = order.Status,
                PaymentMethod = order.PaymentMethod,
                PaymentStatus = order.PaymentStatus,
                OrderDate = order.OrderDate,
                DeliveredAt = order.DeliveredAt,
                OrderDetails = order.OrderDetails.Select(od => new OrderDetailDTO
                {
                    OrderDetailId = od.OrderDetailId,
                    Food = new DTOs.Food.FoodDTO
                    {
                        FoodId = od.Food.FoodId,
                        Name = od.Food.Name,
                        Description = od.Food.Description,
                        Price = od.Food.Price,
                        Rating = od.Food.Rating
                    },
                    Quantity = od.Quantity,
                    Price = od.Price,
                    Notes = od.Notes
                }).ToList()
            };
        }
    }
}
