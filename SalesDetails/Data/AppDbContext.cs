using Microsoft.EntityFrameworkCore;
using SalesDetails.Models;

namespace SalesDetails.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<SalesDetail> SalesDetail { get; set; }
        public DbSet<SalesHeader> SalesHeaders { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SalesDetail>()
                .HasOne(sd => sd.SalesHeader)
                .WithMany(sh => sh.SalesDetails)
                .HasForeignKey(sd => sd.SalesHeaderId);
        }


    }
    }
