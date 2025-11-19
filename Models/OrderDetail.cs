using System.ComponentModel.DataAnnotations;

namespace food_delivery_api.Models
{
    public class OrderDetail
    {
        [Key]
        public int OrderDetailId { get; set; }
        public int OrderId { get; set; }
        public int FoodId { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public string? Notes { get; set; }

        public Order Order { get; set; }
        public Food Food { get; set; }
    }
}
