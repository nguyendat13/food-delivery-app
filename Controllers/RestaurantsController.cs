using food_delivery_api.DTOs.Restaurant;
using FoodDeliveryAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace FoodDeliveryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RestaurantsController : ControllerBase
    {
        private readonly IRestaurantService _restaurantService;

        public RestaurantsController(IRestaurantService restaurantService)
        {
            _restaurantService = restaurantService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<RestaurantDTO>>> GetRestaurants()
        {
            var restaurants = await _restaurantService.GetAllOpenRestaurantsAsync();
            return Ok(restaurants);
        }

        [HttpGet("Owner/{ownerId}")]
        public async Task<ActionResult<IEnumerable<RestaurantDTO>>> GetRestaurantsByOwner(int ownerId)
        {
            var restaurants = await _restaurantService.GetRestaurantsByOwnerAsync(ownerId);
            return Ok(restaurants);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<RestaurantDTO>> GetRestaurant(int id)
        {
            var restaurant = await _restaurantService.GetRestaurantByIdAsync(id);
            if (restaurant == null) return NotFound();
            return Ok(restaurant);
        }

        [HttpPost]
        public async Task<ActionResult<RestaurantDTO>> PostRestaurant(CreateRestaurantDTO dto)
        {
            var created = await _restaurantService.CreateRestaurantAsync(dto);
            return CreatedAtAction(nameof(GetRestaurant), new { id = created.RestaurantId }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutRestaurant(int id, UpdateRestaurantDTO dto)
        {
            var updated = await _restaurantService.UpdateRestaurantAsync(id, dto);
            if (!updated) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRestaurant(int id)
        {
            var deleted = await _restaurantService.DeleteRestaurantAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}
