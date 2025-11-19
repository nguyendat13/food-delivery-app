using food_delivery_api.DTOs.Food;
using food_delivery_api.Models;

namespace FoodDeliveryAPI.Services
{
    public interface IFoodService
    {
        Task<IEnumerable<FoodDTO>> GetAllAvailableFoodsAsync();
        Task<IEnumerable<FoodDTO>> GetFoodsByRestaurantAsync(int restaurantId);
        Task<IEnumerable<FoodDTO>> GetFoodsByCategoryAsync(int categoryId);
        Task<FoodDTO> GetFoodByIdAsync(int id);
        Task<FoodDTO> CreateFoodAsync(CreateFoodDTO dto);
        Task<bool> UpdateFoodAsync(int id, UpdateFoodDTO dto);
        Task<bool> DeleteFoodAsync(int id);
    }
}
