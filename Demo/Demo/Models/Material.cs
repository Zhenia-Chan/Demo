using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Demo.Models
{
    class Material
    {
        public int MaterialId { get; set; }
        public int Name { get; set; }
        public int MinCount { get; set; }
        public int Count { get; set; }
        public int Price { get; set; }

        public int MaterialTipeId { get; set; }
        [ForeignKey ("MaterialTipeId")]
        public MaterialTipe MaterialTipe { get; set; }
        public ICollection<Product> Products { get; set; }
    }
}
