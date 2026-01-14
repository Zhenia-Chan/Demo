using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Models
{
    class Partner
    {
        public int PartnerId { get; set; }
        [StringLength(100)]
        public string Name { get; set; }
        public string Director { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string INN { get; set; }
        public string Rating { get; set; }
        public int PartnerTipeId { get; set; }
        [ForeignKey("PartnerTipe")]
        public PartnerTipe PartnerTipe { get; set; }

        public ICollection<Request> Requests { get; set; }
    }
}
