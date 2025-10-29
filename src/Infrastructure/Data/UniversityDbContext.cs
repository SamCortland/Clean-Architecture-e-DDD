using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data
{
    public class UniversityDbContext : DbContext
    {
        public UniversityDbContext(DbContextOptions<UniversityDbContext> options) : base(options) { }

        public DbSet<Student> Students { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Student>(b =>
            {
                b.HasKey(x => x.Id);
                b.Property(p => p.FullName).HasMaxLength(100).IsRequired();
                b.Property(p => p.Email).HasMaxLength(200).IsRequired();
                b.Property(p => p.RegistrationNumber).HasMaxLength(50).IsRequired();
            });
        }
    }
}
