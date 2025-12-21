
namespace CafeManagement.Models
{
    public class Product
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int CategoryID { get; set; }
        public bool Status { get; set; } = true;
        public decimal Price { get; set; } = 0.00m;
        public string ImageURL { get; set; } = string.Empty;

        // Used by analysis/leaderboards
        public int QuantitySold { get; set; } = 0;

        // Compatibility properties (used by imported CafeManagement code)
        public int Id { get => ProductID; set => ProductID = value; }
        public string Name { get => ProductName; set => ProductName = value; }
        public int CategoryId { get => CategoryID; set => CategoryID = value; }

        // Provide byte[] representation for image when ImageURL stores base64
        public byte[] Image
        {
            get
            {
                if (string.IsNullOrEmpty(ImageURL)) return System.Array.Empty<byte>();
                try { return System.Convert.FromBase64String(ImageURL); }
                catch { return System.Array.Empty<byte>(); }
            }
            set
            {
                ImageURL = (value == null || value.Length == 0) ? string.Empty : System.Convert.ToBase64String(value);
            }
        }
    }
}
