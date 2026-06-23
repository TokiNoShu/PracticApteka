using Microsoft.EntityFrameworkCore;
using PracticApteka.Models;

namespace PracticApteka.Data
{
    public class PharmacyContext : DbContext
    {
        public DbSet<Manufacturer> Manufacturers { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Medication> Medications { get; set; }
        public DbSet<Pharmacist> Pharmacists { get; set; }
        public DbSet<Receipt> Receipts { get; set; }
        public DbSet<ReceiptDetail> ReceiptDetails { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=pharmacy.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Receipt>()
                .HasIndex(r => r.ReceiptNumber)
                .IsUnique();

            modelBuilder.Entity<Medication>()
                .HasOne(m => m.Analog)
                .WithMany()
                .HasForeignKey(m => m.AnalogOfId)
                .OnDelete(DeleteBehavior.SetNull);

            
        }
    }
}
