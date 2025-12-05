using System;
using System.Collections.Generic;
using System.Text;

namespace SalesDatabase.Models
{
    public class Store
    {
        public int StoreId { get; set; }
        public string Name { get; set; } = null!;

        // Navigation property
        public ICollection<Sale> Sales { get; set; } = new List<Sale>();
    }
}
