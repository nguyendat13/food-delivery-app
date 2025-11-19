namespace food_delivery_api.DTOs.Category
{
    public class CreateCategoryDTO
    {
        public string Name { get; set; }
        public string? ImageUrl { get; set; }
        public int DisplayOrder { get; set; } = 0;
    }
}
