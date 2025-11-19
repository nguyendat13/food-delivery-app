using food_delivery_api.DTOs.Auth;
using food_delivery_api.DTOs.User;

namespace food_delivery_api.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDTO> RegisterAsync(RegisterDTO dto);
        Task<AuthResponseDTO> LoginAsync(LoginDTO dto);
        Task<UserDTO> GetProfileAsync(int userId);

    }
}
