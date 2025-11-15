using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Bisin.Domain.Entities;

namespace Bisin.Framework.Data
{
    public class BisinDbContext : DbContext
    {
        public BisinDbContext(DbContextOptions<BisinDbContext> options) : base(options) { }

        public DbSet<Motorcycle> Motorcycles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Motorcycle>(b =>
            {
                b.HasKey(m => m.Id);
                b.Property(m => m.Brand).HasMaxLength(100);
                b.Property(m => m.Model).HasMaxLength(100);
                b.Property(m => m.Color).HasMaxLength(50);
                b.Property(m => m.EngineNumber).HasMaxLength(100);
                b.Property(m => m.ChassisNumber).HasMaxLength(100);
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
