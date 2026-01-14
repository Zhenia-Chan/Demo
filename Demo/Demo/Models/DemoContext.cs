using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Models
{
    class DemoContext : DbContext
    {

        public DbSet<Sotrudnik> Sotrudniks { get; set; }
        public DbSet<Partner> Partners { get; set; }
        public DbSet<Request> Requests { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Material> Materials { get; set; }
        public DbSet<Postavshik> Postavshiks { get; set; }
        public DbSet<PartnerTipe> PartnerTipes { get; set; }
        public DbSet<ProductTipe> ProductTipes { get; set; }
        public DbSet<MaterialTipe> MaterialTipes { get; set; }

        public DemoContext() 
        {
            Database.EnsureCreated();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=DBDemo;Trusted_Connection=True;");
        }
    }
}
