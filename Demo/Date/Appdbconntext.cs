using Demo.Models;
using Microsoft.EntityFrameworkCore;

namespace Demo.Date
{
    public class Appdbconntext:DbContext
    {
        public Appdbconntext(DbContextOptions<Appdbconntext> options) :base(options) { }
      public DbSet<Customer> Customers { get; set; }
        public DbSet<ArtPiece> ArtPieces { get; set; }  
        public DbSet<Category> Categories { get; set; }
        public DbSet<LoyaltyCard> LoyaltyCards { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           modelBuilder.Entity<ArtPiece>().HasOne(u=>u.Customer).WithMany(p=>p.ArtPieces).HasForeignKey(i=>i.CustomerID).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Category>().HasMany(m => m.ArtPieces).WithMany(i => i.Categories);
            modelBuilder.Entity<LoyaltyCard>().HasOne(u=>u.Customer).WithOne(u=>u.LoyaltyCard).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
