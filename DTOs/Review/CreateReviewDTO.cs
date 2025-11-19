namespace food_delivery_api.DTOs.Review
{
    public class CreateReviewDTO
    {
        public int UserId { get; set; }
        public int OrderId { get; set; }
        public int? RestaurantId { get; set; }
        public int? FoodId { get; set; }
        public int Rating { get; set; }
        public string? Comment { get; set; }
    }
}
