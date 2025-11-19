using food_delivery_api.DTOs.Role;

namespace food_delivery_api.Services
{
    public interface IRoleService
    {
        Task<List<RoleDTO>> GetAllRolesAsync();
        Task<RoleDTO> GetRoleByIdAsync(int id);
        Task<RoleDTO> CreateRoleAsync(CreateRoleDTO dto);
        Task<RoleDTO> UpdateRoleAsync(int id, UpdateRoleDTO dto);
        Task<bool> DeleteRoleAsync(int id);

        // Thêm API nâng cao
        Task<bool> AssignRoleToUser(int userId, int roleId);
        Task<List<RoleDTO>> GetUserRoles(int userId);
    }
}
