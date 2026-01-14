using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Demo.Models
{
    class Product
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public double MinimalPrice { get; set; }
        public string Size { get; set; } //Пример 10x10x10


        public int ProductTipeId { get; set; }
        [ForeignKey ("ProductTipeId")]
        public ProductTipe ProductTipe { get; set; }

        public int MaterialId { get; set; }
        [ForeignKey("MaterialId")]
        public Material Material { get; set; }
        public ICollection<Request> Requests { get; set; }
    }
}
