using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace G_NET_9_EF01
{
    internal class ApplicationDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=.\SQLEXPRESS;Database=G_NET_9_EF01;Trusted_Connection=True;TrustServerCertificate=True;");
        }



        public DbSet<Modles.Categories> Categories { get; set; }    
        public DbSet<Modles.Books> Products { get; set; }
        public DbSet<Modles.Auther> Orders { get; set; }

    }
}

