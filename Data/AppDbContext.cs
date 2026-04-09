using InternetShop.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace InternetShop.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Смартфон X100", Price = 29990, Description = "Отличный смартфон с большим экраном.", Category = "Electronics", StockCount = 10, ImageUrl = "" },
                new Product { Id = 2, Name = "Ноутбук Pro 15", Price = 59990, Description = "Мощный ноутбук для работы и игр.", Category = "Electronics", StockCount = 5, ImageUrl = "" },
                new Product { Id = 3, Name = "Наушники AirSound", Price = 4990, Description = "Беспроводные наушники с шумоподавлением.", Category = "Electronics", StockCount = 20, ImageUrl = "" },
                new Product { Id = 4, Name = "Умные часы FitBand", Price = 7490, Description = "Отслеживайте активность и сон.", Category = "Electronics", StockCount = 8, ImageUrl = "" },
                new Product { Id = 5, Name = "Футболка хлопок", Price = 990, Description = "Удобная хлопковая футболка.", Category = "Clothing", StockCount = 30, ImageUrl = "" },
                new Product { Id = 6, Name = "Джинсы классические", Price = 2990, Description = "Классические джинсы синего цвета.", Category = "Clothing", StockCount = 15, ImageUrl = "" }
            );
        }
    }
}