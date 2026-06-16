using _15_CRUD_ServiceLayer_Student.Models;
using Microsoft.EntityFrameworkCore;

namespace _15_CRUD_ServiceLayer_Student.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
            : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>()
                .Property(s => s.Name)
                .IsRequired();

            modelBuilder.Entity<Student>()
                .Property(s => s.City)
                .IsRequired();

            base.OnModelCreating(modelBuilder);
        }
    }
}
