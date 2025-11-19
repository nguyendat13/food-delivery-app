using System.ComponentModel.DataAnnotations;

namespace food_delivery_api.Models
{
    public class Role
    {
        [Key]
        public int RoleId { get; set; }
        [Required]
        public string Name { get; set; }
        public ICollection<User> Users { get; set; }

    }
}
