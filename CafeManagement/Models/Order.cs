
namespace CafeManagement.Models
{
    public class Order
    {
        public int OrderID { get; set; }
        public DateTime CheckIn { get; set; } = DateTime.Now;
        public DateTime? CheckOut { get; set; }
        public int TableID { get; set; }
        public decimal Discount { get; set; } = 0.00m;
        public decimal TotalPrice { get; set; } = 0.00m;
        public int Status { get; set; } = 0;
    }
}
