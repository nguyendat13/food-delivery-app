using food_delivery_api.DTOs.Restaurant;
using food_delivery_api.Models;

namespace FoodDeliveryAPI.Services
{
    public interface IRestaurantService
    {
        Task<IEnumerable<RestaurantDTO>> GetAllOpenRestaurantsAsync();
        Task<IEnumerable<RestaurantDTO>> GetRestaurantsByOwnerAsync(int ownerId);
        Task<RestaurantDTO> GetRestaurantByIdAsync(int id);
        Task<RestaurantDTO> CreateRestaurantAsync(CreateRestaurantDTO dto);
        Task<bool> UpdateRestaurantAsync(int id, UpdateRestaurantDTO dto);
        Task<bool> DeleteRestaurantAsync(int id);
        Task<bool> RestaurantExistsAsync(int id);
    }
}
