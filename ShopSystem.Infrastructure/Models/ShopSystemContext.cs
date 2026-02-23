using Microsoft.EntityFrameworkCore;
using ShopSystem.Infrastructure.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ShopSystem.Infrastructure 
{
    public class ShopSystemContext : DbContext
    {
        public DbSet<BaseProductModel> Products { get; set; }
        public DbSet<ElectronicModel> Electronics { get; set; }
        public DbSet<BookModel> Books { get; set; }
        public DbSet<CategoryModel> Categories { get; set; }
        public DbSet<ProductDetailsModel> Details { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            
            optionsBuilder.UseSqlite("Data Source=shopsystem.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<BaseProductModel>().ToTable("BaseProducts");
            modelBuilder.Entity<ElectronicModel>().ToTable("Electronics");
            modelBuilder.Entity<BookModel>().ToTable("Books");

            modelBuilder.Entity<CategoryModel>()
                .HasMany(c => c.Products)
                .WithOne(p => p.Category)
                .HasForeignKey(p => p.CategoryId);

            modelBuilder.Entity<BaseProductModel>()
                .HasOne(p => p.Details)
                .WithOne(d => d.Product)
                .HasForeignKey<ProductDetailsModel>(d => d.BaseProductModelId);
        }
    }
}