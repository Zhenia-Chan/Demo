using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Demo.Models
{
    class PartnerTipe
    {
        public int PartnerTipeId { get; set; }
        public string TipeName { get; set; }
        public ICollection<Partner> Partners { get; set; }
    }
}
