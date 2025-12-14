using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace P02_SalesDatabase.Model
{
    internal class Product
    {
        public int ProductId { get; set; }
        [MaxLength(50)]
        public string Name { get; set; }
        public int Quantity { get; set; }
        [MaxLength(250)]
        public string Description { get; set; } = "No description";
        public decimal Price { get; set; }

        public List<Sale> Sales { get; set; }
    }
}
