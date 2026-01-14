using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Demo.Models
{
    class ProductTipe
    {
        public int ProductTipeId { get; set; }
        public string ProductTipeName { get; set; }

        public ICollection<Product> Products { get; set; }
    }
}
