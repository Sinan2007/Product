using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductData.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public string? Name { get; set; } = null!;
        public string? Type { get; set; } = null!;  
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string Code
        {
            get
            {
                var namePart = !string.IsNullOrEmpty(Name) && Name.Length >= 2
                    ? Name.Substring(0, 2)
                    : Name ?? "";

                var typePart = !string.IsNullOrEmpty(Type) && Type.Length >= 3
                    ? Type.Substring(0, 3)
                    : Type ?? "";

                return $"{namePart}{typePart}000{Id}";
            }

        }
    }

}
