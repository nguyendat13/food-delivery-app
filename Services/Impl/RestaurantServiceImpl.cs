using food_delivery_api.Data;
using food_delivery_api.DTOs.Restaurant;
using food_delivery_api.DTOs.User;
using food_delivery_api.Models;
using Microsoft.EntityFrameworkCore;

namespace FoodDeliveryAPI.Services
{
    public class RestaurantServiceImpl : IRestaurantService
    {
        private readonly ApplicationDbContext _context;

        public RestaurantServiceImpl(ApplicationDbContext context)
        {
            _context = context;
        }

        private RestaurantDTO MapToDTO(Restaurant r)
        {
            return new RestaurantDTO
            {
                RestaurantId = r.RestaurantId,
                Name = r.Name,
                Description = r.Description,
                Address = r.Address,
                Phone = r.Phone,
                ImageUrl = r.ImageUrl,
                Rating = r.Rating,
                DeliveryTime = r.DeliveryTime,
                DeliveryFee = r.DeliveryFee,
                IsOpen = r.IsOpen,
                Owner = new UserDTO
                {
                    UserId = r.Owner.UserId,
                    FullName = r.Owner.FullName,
                    Email = r.Owner.Email,
                    Phone = r.Owner.Phone,
                    RoleId = r.Owner.RoleId,
                    Address = r.Owner.Address
                }
            };
        }

        public async Task<IEnumerable<RestaurantDTO>> GetAllOpenRestaurantsAsync()
        {
            var restaurants = await _context.Restaurants
                .Where(r => r.IsOpen)
                .Include(r => r.Owner)
                .ToListAsync();

            return restaurants.Select(MapToDTO);
        }

        public async Task<IEnumerable<RestaurantDTO>> GetRestaurantsByOwnerAsync(int ownerId)
        {
            var restaurants = await _context.Restaurants
                .Where(r => r.OwnerId == ownerId)
                .Include(r => r.Owner)
                .ToListAsync();

            return restaurants.Select(MapToDTO);
        }

        public async Task<RestaurantDTO> GetRestaurantByIdAsync(int id)
        {
            var r = await _context.Restaurants
                .Include(r => r.Owner)
                .Include(r => r.Foods)
                .ThenInclude(f => f.Category)
                .FirstOrDefaultAsync(r => r.RestaurantId == id);

            if (r == null) return null;
            return MapToDTO(r);
        }

        public async Task<RestaurantDTO> CreateRestaurantAsync(CreateRestaurantDTO dto)
        {
            var restaurant = new Restaurant
            {
                OwnerId = dto.OwnerId,
                Name = dto.Name,
                Description = dto.Description,
                Address = dto.Address,
                Phone = dto.Phone,
                ImageUrl = dto.ImageUrl,
                DeliveryFee = dto.DeliveryFee ?? 0,
                IsOpen = true,
                CreatedAt = DateTime.Now
            };

            _context.Restaurants.Add(restaurant);
            await _context.SaveChangesAsync();

            await _context.Entry(restaurant).Reference(r => r.Owner).LoadAsync();

            return MapToDTO(restaurant);
        }

        public async Task<bool> UpdateRestaurantAsync(int id, UpdateRestaurantDTO dto)
        {
            var restaurant = await _context.Restaurants.FindAsync(id);
            if (restaurant == null) return false;

            if (!string.IsNullOrEmpty(dto.Name)) restaurant.Name = dto.Name;
            if (!string.IsNullOrEmpty(dto.Description)) restaurant.Description = dto.Description;
            if (!string.IsNullOrEmpty(dto.Address)) restaurant.Address = dto.Address;
            if (!string.IsNullOrEmpty(dto.Phone)) restaurant.Phone = dto.Phone;
            if (dto.DeliveryFee.HasValue) restaurant.DeliveryFee = dto.DeliveryFee.Value;
            if (dto.IsOpen.HasValue) restaurant.IsOpen = dto.IsOpen.Value;

            _context.Entry(restaurant).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteRestaurantAsync(int id)
        {
            var restaurant = await _context.Restaurants.FindAsync(id);
            if (restaurant == null) return false;

            _context.Restaurants.Remove(restaurant);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RestaurantExistsAsync(int id)
        {
            return await _context.Restaurants.AnyAsync(e => e.RestaurantId == id);
        }
    }
}
