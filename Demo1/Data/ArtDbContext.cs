
using Microsoft.EntityFrameworkCore;
using Demo1.Models;

namespace Demo1.Data
{
    public class ArtDbContext : DbContext
    {
        public ArtDbContext(DbContextOptions<ArtDbContext> options) : base(options)
        {
        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<ArtPiece> ArtPieces { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<LoyaltyCard> LoyaltyCards { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // one-to-one Customer <-> LoyaltyCard
            modelBuilder.Entity<LoyaltyCard>()
                .HasOne(lc => lc.Customer)
                .WithOne(c => c.LoyaltyCard)
                .HasForeignKey<LoyaltyCard>(lc => lc.CustomerId);

            // one-to-many Customer <-> ArtPiece
            modelBuilder.Entity<ArtPiece>()
                .HasOne(ap => ap.Customer)
                .WithMany(c => c.ArtPieces)
                .HasForeignKey(ap => ap.CustomerId);

            // many-to-many Category <-> ArtPiece
            modelBuilder.Entity<Category>()
                .HasMany(c => c.ArtPieces)
                .WithMany(ap => ap.Categories)
                .UsingEntity(j => j.ToTable("ArtPieceCategory"));

            // Unique constraint for Category Name
            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasIndex(e => e.Name).IsUnique();
            });

            // Unique constraint for LoyaltyCard CardNumber
            modelBuilder.Entity<LoyaltyCard>(entity =>
            {
                entity.HasIndex(e => e.CardNumber).IsUnique();
            });
        }
    }
}
