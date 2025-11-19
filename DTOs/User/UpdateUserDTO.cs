namespace food_delivery_api.DTOs.User
{
    public class UpdateUserDTO
    {
        public string? FullName { get; set; }
        public string Email { get; set; }

        public string? Phone { get; set; }
        public string? Address { get; set; }
        public int? RoleId { get; set; } // chỉ SuperAdmin/Admin mới update

    }
}
