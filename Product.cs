using System.Collections.Generic;

namespace SmartMartApp.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;

        public ICollection<SalesRecord> SalesRecords { get; set; } = new List<SalesRecord>();
    }
}
