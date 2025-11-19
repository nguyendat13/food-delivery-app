using System.ComponentModel.DataAnnotations;

namespace food_delivery_api.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required]
        public string Name { get; set; }

        public string? ImageUrl { get; set; }
        public int DisplayOrder { get; set; } = 0;

        public ICollection<Food> Foods { get; set; }
    }
}
