using System.Collections.Generic;

namespace SmartMartApp.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;

        public ICollection<SalesRecord> SalesRecords { get; set; } = new List<SalesRecord>();
    }
}
