namespace food_delivery_api.DTOs.Cart
{
    public class CreateCartDTO
    {
        public int UserId { get; set; }
        public int FoodId { get; set; }
        public int Quantity { get; set; }
    }
}
