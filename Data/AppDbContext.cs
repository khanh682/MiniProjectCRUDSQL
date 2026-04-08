using Microsoft.EntityFrameworkCore;
using MiniProjectSQL.Models;

namespace MiniProjectSQL.Data

{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Product> Products { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>().ToTable("products");
            modelBuilder.Entity<Product>()
                .Property(p => p.Id).HasColumnName("id");

            modelBuilder.Entity<Product>()
                .Property(p => p.Name).HasColumnName("name");

            modelBuilder.Entity<Product>()
                .Property(p => p.Price).HasColumnName("price");



            base.OnModelCreating(modelBuilder);
        }
    }
}
