namespace food_delivery_api.DTOs.User
{
    public class UserDTO
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string RoleName { get; set; }
        public int RoleId { get; set; }
        public string? Address { get; set; }
    }
}
