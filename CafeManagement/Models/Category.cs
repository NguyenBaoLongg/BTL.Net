
namespace CafeManagement.Models
{
    public class Category
    {
        public int CategoryID { get; set; }
        public string CategoryName { get; set; } = string.Empty;

        // Compatibility properties used by imported CafeManagement code
        public int Id { get => CategoryID; set => CategoryID = value; }
        public string Name { get => CategoryName; set => CategoryName = value; }
    }
}
