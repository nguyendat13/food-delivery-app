using food_delivery_api.Data;
using food_delivery_api.DTOs.Role;
using food_delivery_api.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace food_delivery_api.Services.RoleService
{
    public class RoleServiceImpl : IRoleService
    {
        private readonly ApplicationDbContext _context;

        public RoleServiceImpl(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<RoleDTO>> GetAllRolesAsync()
        {
            return await _context.Roles
                .Select(r => new RoleDTO
                {
                    RoleId = r.RoleId,
                    Name = r.Name
                })
                .ToListAsync();
        }

        public async Task<RoleDTO> GetRoleByIdAsync(int id)
        {
            var role = await _context.Roles.FindAsync(id);
            if (role == null) return null;

            return new RoleDTO
            {
                RoleId = role.RoleId,
                Name = role.Name
            };
        }

        public async Task<RoleDTO> CreateRoleAsync(CreateRoleDTO dto)
        {
            var role = new Role { Name = dto.Name };

            await _context.Roles.AddAsync(role);
            await _context.SaveChangesAsync();

            return new RoleDTO
            {
                RoleId = role.RoleId,
                Name = role.Name
            };
        }

        public async Task<RoleDTO> UpdateRoleAsync(int id, UpdateRoleDTO dto)
        {
            var role = await _context.Roles.FindAsync(id);
            if (role == null) return null;

            role.Name = dto.Name;

            await _context.SaveChangesAsync();

            return new RoleDTO
            {
                RoleId = role.RoleId,
                Name = role.Name
            };
        }

        public async Task<bool> DeleteRoleAsync(int id)
        {
            var role = await _context.Roles.FindAsync(id);
            if (role == null) return false;

            _context.Roles.Remove(role);
            await _context.SaveChangesAsync();
            return true;
        }

        // ---------------- CUSTOM API ----------------

        public async Task<bool> AssignRoleToUser(int userId, int roleId)
        {
            var user = await _context.Users.FindAsync(userId);
            var role = await _context.Roles.FindAsync(roleId);

            if (user == null || role == null) return false;

            user.RoleId = roleId;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<RoleDTO>> GetUserRoles(int userId)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.UserId == userId);

            if (user == null || user.Role == null) return new List<RoleDTO>();

            return new List<RoleDTO>()
            {
                new RoleDTO
                {
                    RoleId = user.Role.RoleId,
                    Name = user.Role.Name
                }
            };
        }
    }
}
