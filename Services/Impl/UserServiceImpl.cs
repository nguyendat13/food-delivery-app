using food_delivery_api.Data;
using food_delivery_api.DTOs.User;
using food_delivery_api.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace food_delivery_api.Services
{
    public class UserServiceImpl : IUserService
    {
        private readonly ApplicationDbContext _context;

        public UserServiceImpl(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<UserDTO> GetUserByIdAsync(int id)
        {
            var u = await _context.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.UserId == id);
            if (u == null) return null;

            return MapToDTO(u);
        }

        public async Task<IEnumerable<UserDTO>> GetAllUsersAsync()
        {
            var users = await _context.Users.Include(u => u.Role).ToListAsync();
            return users.Select(u => MapToDTO(u));
        }

        public async Task<UserDTO> CreateUserAsync(CreateUserDTO dto)
        {
            // Validate role
            var role = await _context.Roles.FindAsync(dto.RoleId);
            if (role == null) throw new Exception("Role không hợp lệ");

            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                Phone = dto.Phone,
                PasswordHash = HashPassword(dto.Password),
                RoleId = dto.RoleId,
                Address = dto.Address,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Load role để map
            await _context.Entry(user).Reference(u => u.Role).LoadAsync();

            return MapToDTO(user);
        }

        public async Task<bool> UpdateUserAsync(int id, UpdateUserDTO dto)
        {
            var user = await _context.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.UserId == id);
            if (user == null) return false;

            if (!string.IsNullOrEmpty(dto.FullName)) user.FullName = dto.FullName;
            if (!string.IsNullOrEmpty(dto.Email))
            {
                if (await _context.Users.AnyAsync(u => u.Email == dto.Email && u.UserId != id))
                    throw new Exception("Email đã tồn tại!");
                user.Email = dto.Email;
            }
            if (!string.IsNullOrEmpty(dto.Phone)) user.Phone = dto.Phone;
            if (!string.IsNullOrEmpty(dto.Address)) user.Address = dto.Address;

            if (dto.RoleId.HasValue)
            {
                var role = await _context.Roles.FindAsync(dto.RoleId.Value);
                if (role == null) throw new Exception("Role không hợp lệ");
                user.RoleId = dto.RoleId.Value;
            }

            _context.Entry(user).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return false;

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UserExistsAsync(int id)
        {
            return await _context.Users.AnyAsync(u => u.UserId == id);
        }

        public async Task<UserDTO> GetProfileAsync(int userId)
        {
            var user = await _context.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.UserId == userId);
            if (user == null) return null;

            return MapToDTO(user);
        }

        // --- Helper ---
        private UserDTO MapToDTO(User u)
        {
            return new UserDTO
            {
                UserId = u.UserId,
                FullName = u.FullName,
                Email = u.Email,
                Phone = u.Phone,
                RoleId = u.RoleId,
                RoleName = u.Role?.Name,
                Address = u.Address
            };
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
    }
}
