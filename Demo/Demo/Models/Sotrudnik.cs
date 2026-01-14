using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Demo.Models
{
    class Sotrudnik
    {
        public int SotrudnikId { get; set; }
        [StringLength(100)]
        public string Name { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        [StringLength(20)]
        public string Role { get; set; }

        public ICollection<Request> Requests { get; set; }
    }
}
