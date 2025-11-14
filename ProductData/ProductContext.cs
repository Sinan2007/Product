using Microsoft.EntityFrameworkCore;
using ProductData.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductData
{
    public class ProductContext:DbContext
    {
        public ProductContext(DbContextOptions<ProductContext> options)
            : base(options)
        { 
        }
        public DbSet<Product> Products { get; set; }
    }
}
