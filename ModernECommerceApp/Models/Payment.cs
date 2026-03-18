using System.ComponentModel.DataAnnotations;

namespace ModernECommerceApp.Models
{
    public class Payment
    {
        public int Id { get; set; }
        [Required]
        public int OrderId { get; set; }
        public virtual Order Order { get; set; }
        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
        [Required]
        public int Amount { get; set; }
        [Required]
        public string PaymentMethod { get; set; }
        public string TransactionId { get; set; }
        public string Status { get; set; }//Pending, Completed, Failed, Refunded
    }
}
