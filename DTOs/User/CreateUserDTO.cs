namespace food_delivery_api.DTOs.User
{
    public class CreateUserDTO
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Password { get; set; }
        public int RoleId { get; set; } = 3; // mặc định Customer có RoleId = 3
        public string? Address { get; set; }
    }
}
