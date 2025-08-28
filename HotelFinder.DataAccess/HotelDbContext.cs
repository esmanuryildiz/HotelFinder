using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HotelFinder.Entities;
using Microsoft.EntityFrameworkCore;

namespace HotelFinder.DataAccess
{
    public class HotelDbContext: DbContext //DbContext, Entity Framework Core'un ana sınıfıdır
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder); //uygulamanızın SQL Server veritabanına bağlanacağını belirtir. 
            optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=HotelDb;Integrated Security=true;TrustServerCertificate=true;");

        }
        public DbSet<Hotel> Hotels { get; set; }
        //. DbSet, veritabanındaki bir tabloyu temsil eder. 
    }
}
