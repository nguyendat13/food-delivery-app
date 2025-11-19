using food_delivery_api.DTOs;
using food_delivery_api.DTOs.Food;
using FoodDeliveryAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace FoodDeliveryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FoodsController : ControllerBase
    {
        private readonly IFoodService _foodService;

        public FoodsController(IFoodService foodService)
        {
            _foodService = foodService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<FoodDTO>>> GetFoods()
        {
            var foods = await _foodService.GetAllAvailableFoodsAsync();
            return Ok(foods);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<FoodDTO>> GetFood(int id)
        {
            var food = await _foodService.GetFoodByIdAsync(id);
            if (food == null) return NotFound();
            return Ok(food);
        }

        [HttpGet("Restaurant/{restaurantId}")]
        public async Task<ActionResult<IEnumerable<FoodDTO>>> GetFoodsByRestaurant(int restaurantId)
        {
            var foods = await _foodService.GetFoodsByRestaurantAsync(restaurantId);
            return Ok(foods);
        }

        [HttpGet("Category/{categoryId}")]
        public async Task<ActionResult<IEnumerable<FoodDTO>>> GetFoodsByCategory(int categoryId)
        {
            var foods = await _foodService.GetFoodsByCategoryAsync(categoryId);
            return Ok(foods);
        }

        [HttpPost]
        public async Task<ActionResult<FoodDTO>> PostFood(CreateFoodDTO dto)
        {
            var created = await _foodService.CreateFoodAsync(dto);
            return CreatedAtAction(nameof(GetFood), new { id = created.FoodId }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutFood(int id, UpdateFoodDTO dto)
        {
            var updated = await _foodService.UpdateFoodAsync(id, dto);
            if (!updated) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFood(int id)
        {
            var deleted = await _foodService.DeleteFoodAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}
