using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Demo.Models
{
    class Postavshik
    {
        public int PostavshikId { get; set; }
        public string Name { get; set; }
        public string INN { get; set; }
        public ICollection<Material> Materials { get; set; }
    }
}
