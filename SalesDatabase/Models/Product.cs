using System;
using System.Collections.Generic;
using System.Text;

namespace SalesDatabase.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = null!;
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; } = "No description";

        // Navigation property
        public ICollection<Sale> Sales { get; set; } = new List<Sale>();
    }
}
