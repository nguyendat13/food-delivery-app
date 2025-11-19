using System.ComponentModel.DataAnnotations;

namespace food_delivery_api.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public int RestaurantId { get; set; }
        public int? DriverId { get; set; }

        [Required]
        public string DeliveryAddress { get; set; }

        public decimal TotalAmount { get; set; }
        public decimal DeliveryFee { get; set; }

        [Required]
        public string Status { get; set; } = "Pending";

        [Required]
        public string PaymentMethod { get; set; }

        [Required]
        public string PaymentStatus { get; set; } = "Pending";

        public DateTime OrderDate { get; set; } = DateTime.Now;
        public DateTime? DeliveredAt { get; set; }
        public string? Notes { get; set; }

        public User Customer { get; set; }
        public Restaurant Restaurant { get; set; }
        public User? Driver { get; set; }
        // Thêm collection navigation
        public ICollection<OrderDetail> OrderDetails { get; set; }
        public ICollection<Review> Reviews { get; set; }
    }
}
