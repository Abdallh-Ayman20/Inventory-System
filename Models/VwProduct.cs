using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class VwProduct
    {
        [DisplayName("Product Id")]
        public int ProductId { get; set; }
        public string Title { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string Image { get; set; }

        [DisplayName("Category Name")]
        public string CategoryName { get; set; }
        
    }
}
