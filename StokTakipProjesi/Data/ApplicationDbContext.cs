using Microsoft.EntityFrameworkCore;
using StokTakipProjesi.Models;

namespace StokTakipProjesi.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Urun> Urunler { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            modelBuilder.Entity<Urun>()
                .Property(u => u.Ad)
                .IsRequired()
                .HasMaxLength(100);
                
            modelBuilder.Entity<Urun>()
                .Property(u => u.Fiyat)
                .HasColumnType("decimal(18,2)");
        }
    }
}
