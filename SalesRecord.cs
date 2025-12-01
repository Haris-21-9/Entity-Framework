using System;
using System.ComponentModel.DataAnnotations;

namespace SmartMartApp.Models
{
    public class SalesRecord
    {
        [Key]
        public int SaleId { get; set; }
        public int CustomerId { get; set; }
        public int ProductId { get; set; }
        public DateTime SaleDate { get; set; }

        public Customer Customer { get; set; } = default!;
        public Product Product { get; set; } = default!;
    }
}
