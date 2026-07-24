using E_Commerce.Domain.Entities.Products;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Infrastructure.Data
{
    //internal class StoreDbContext : DbContext
    //{
    //    public StoreDbContext(DbContextOptions<StoreDbContext> options) : base(options)
    //    {
    //    }
    //}

    internal class StoreDbContext(DbContextOptions<StoreDbContext> options) : DbContext(options)
    {
        
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductBrand> ProductBrands { get; set; }
        public DbSet<ProductType> ProductTypes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly()); // Way 1
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(StoreDbContext).Assembly); // way 2
            
            // base.OnModelCreating(modelBuilder);
        }

    }
}
