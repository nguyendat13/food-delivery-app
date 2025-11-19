using food_delivery_api.DTOs.Role;
using food_delivery_api.Services;
using food_delivery_api.Services.RoleService;
using Microsoft.AspNetCore.Mvc;

namespace food_delivery_api.Controllers
{
    [ApiController]
    [Route("api/roles")]
    public class RoleController : ControllerBase
    {
        private readonly IRoleService _service;

        public RoleController(IRoleService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllRolesAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var role = await _service.GetRoleByIdAsync(id);
            if (role == null) return NotFound();

            return Ok(role);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateRoleDTO dto)
        {
            return Ok(await _service.CreateRoleAsync(dto));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateRoleDTO dto)
        {
            var updated = await _service.UpdateRoleAsync(id, dto);
            if (updated == null) return NotFound();

            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var ok = await _service.DeleteRoleAsync(id);
            if (!ok) return NotFound();

            return Ok(new { message = "Role deleted successfully." });
        }

        // ----------------- CUSTOM API -----------------

        [HttpPost("assign/{userId}/{roleId}")]
        public async Task<IActionResult> AssignRole(int userId, int roleId)
        {
            var ok = await _service.AssignRoleToUser(userId, roleId);
            if (!ok) return BadRequest("User hoặc Role không tồn tại");

            return Ok(new { message = "Gán role thành công" });
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUserRoles(int userId)
        {
            return Ok(await _service.GetUserRoles(userId));
        }
    }
}
