using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApiNight.DataAccessLayer.Context
{
    public class ApiContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("server=DESKTOP-RMFOEGS\\SQLEXPRESS;database=MyApiNightDb;integrated security=true;TrustServerCertificate=True;");
        }
        public DbSet<MyApiNight.EntityLayer.Concrete.Category> Categories { get; set; }
        public DbSet<MyApiNight.EntityLayer.Concrete.Product> Products { get; set; }

    }
}
