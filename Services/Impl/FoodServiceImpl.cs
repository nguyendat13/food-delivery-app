using food_delivery_api.Data;
using food_delivery_api.DTOs;
using food_delivery_api.DTOs.Food;
using food_delivery_api.Models;
using Microsoft.EntityFrameworkCore;

namespace FoodDeliveryAPI.Services
{
    public class FoodServiceImpl : IFoodService
    {
        private readonly ApplicationDbContext _context;

        public FoodServiceImpl(ApplicationDbContext context)
        {
            _context = context;
        }

        private FoodDTO MapToDTO(Food food)
        {
            return new FoodDTO
            {
                FoodId = food.FoodId,
                Name = food.Name,
                Description = food.Description,
                Price = food.Price,
                ImageUrl = food.ImageUrl,
                IsAvailable = food.IsAvailable,
                Rating = food.Rating,
                RestaurantId = food.RestaurantId,
                RestaurantName = food.Restaurant?.Name,
                CategoryId = food.CategoryId,
                CategoryName = food.Category?.Name
            };
        }

        public async Task<IEnumerable<FoodDTO>> GetAllAvailableFoodsAsync()
        {
            var foods = await _context.Foods
                .Include(f => f.Restaurant)
                .Include(f => f.Category)
                .Where(f => f.IsAvailable)
                .ToListAsync();

            return foods.Select(MapToDTO);
        }

        public async Task<IEnumerable<FoodDTO>> GetFoodsByRestaurantAsync(int restaurantId)
        {
            var foods = await _context.Foods
                .Include(f => f.Category)
                .Include(f => f.Restaurant)
                .Where(f => f.RestaurantId == restaurantId && f.IsAvailable)
                .ToListAsync();

            return foods.Select(MapToDTO);
        }

        public async Task<IEnumerable<FoodDTO>> GetFoodsByCategoryAsync(int categoryId)
        {
            var foods = await _context.Foods
                .Include(f => f.Category)
                .Include(f => f.Restaurant)
                .Where(f => f.CategoryId == categoryId && f.IsAvailable)
                .ToListAsync();

            return foods.Select(MapToDTO);
        }

        public async Task<FoodDTO> GetFoodByIdAsync(int id)
        {
            var food = await _context.Foods
                .Include(f => f.Category)
                .Include(f => f.Restaurant)
                .FirstOrDefaultAsync(f => f.FoodId == id);

            if (food == null) return null;

            return MapToDTO(food);
        }

        public async Task<FoodDTO> CreateFoodAsync(CreateFoodDTO dto)
        {
            var food = new Food
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                ImageUrl = dto.ImageUrl,
                RestaurantId = dto.RestaurantId,
                CategoryId = dto.CategoryId,
                IsAvailable = true
            };

            _context.Foods.Add(food);
            await _context.SaveChangesAsync();

            return MapToDTO(food);
        }

        public async Task<bool> UpdateFoodAsync(int id, UpdateFoodDTO dto)
        {
            var food = await _context.Foods.FindAsync(id);
            if (food == null) return false;

            food.Name = dto.Name;
            food.Description = dto.Description;
            food.Price = dto.Price;
            food.ImageUrl = dto.ImageUrl;
            food.IsAvailable = dto.IsAvailable;
            food.CategoryId = dto.CategoryId;

            _context.Foods.Update(food);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteFoodAsync(int id)
        {
            var food = await _context.Foods.FindAsync(id);
            if (food == null) return false;

            _context.Foods.Remove(food);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
