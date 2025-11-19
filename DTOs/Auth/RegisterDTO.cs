namespace food_delivery_api.DTOs.Auth
{
    public class RegisterDTO
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Password { get; set; }
        public int? RoleId { get; set; } // chỉ SuperAdmin/Admin mới gán
        public string? Address { get; set; }
    }
}
