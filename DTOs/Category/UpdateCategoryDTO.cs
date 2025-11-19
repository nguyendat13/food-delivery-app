namespace food_delivery_api.DTOs.Category
{
    public class UpdateCategoryDTO
    {
        public string? Name { get; set; }
        public string? ImageUrl { get; set; }
        public int? DisplayOrder { get; set; }
    }
}
