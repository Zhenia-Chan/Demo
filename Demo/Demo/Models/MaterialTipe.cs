
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Demo.Models
{
    class MaterialTipe
    {
        public int MaterialTipeId { get; set; }
        public string MaterialTipeName { get; set; }
        public string BrokenProcent { get; set; }
        public ICollection<Material> Materials { get; set; }
    }
}
