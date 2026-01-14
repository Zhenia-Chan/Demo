using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Models
{
    class Request
    {
        public int RequestId { get; set; }
        public string Status { get; set; }
        public DateOnly RequestDate { get; set; }
        public int Count { get; set; }
        public double Price { get; set; }



        public int PartnerId { get; set; }
        [ForeignKey ("PartnerId")]
        public Partner Partner { get; set; }

        public int SotrudnikId { get; set; }
        [ForeignKey("SotrudnikId")]
        public Sotrudnik Sotrudnik { get; set; }

        public int ProductId { get; set; }
        [ForeignKey("ProductId")]
        public Product Product { get; set; }
    }
}
