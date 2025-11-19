using food_delivery_api.DTOs.Order;
using food_delivery_api.Services.OrderService;
using Microsoft.AspNetCore.Mvc;

namespace food_delivery_api.Controllers
{
    [ApiController]
    [Route("api/orders")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _service;

        public OrdersController(IOrderService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllOrdersAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var order = await _service.GetOrderByIdAsync(id);
            if (order == null) return NotFound();
            return Ok(order);
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUser(int userId)
        {
            return Ok(await _service.GetOrdersByUserAsync(userId));
        }

        [HttpGet("restaurant/{restaurantId}")]
        public async Task<IActionResult> GetByRestaurant(int restaurantId)
        {
            return Ok(await _service.GetOrdersByRestaurantAsync(restaurantId));
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateOrderDTO dto)
        {
            var order = await _service.CreateOrderAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = order.OrderId }, order);
        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, UpdateOrderStatusDTO dto)
        {
            var ok = await _service.UpdateOrderStatusAsync(id, dto.Status);
            if (!ok) return NotFound();
            return Ok(new { message = "Cập nhật trạng thái thành công" });
        }

        [HttpPut("{id}/assign/{driverId}")]
        public async Task<IActionResult> AssignDriver(int id, int driverId)
        {
            var ok = await _service.AssignDriverAsync(id, driverId);
            if (!ok) return NotFound();
            return Ok(new { message = "Gán tài xế thành công" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var ok = await _service.DeleteOrderAsync(id);
            if (!ok) return NotFound();
            return Ok(new { message = "Xóa đơn hàng thành công" });
        }
    }
}
