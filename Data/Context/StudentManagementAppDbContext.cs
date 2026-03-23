using Microsoft.EntityFrameworkCore;
using StudentManagementApp.Data.Entities;

namespace StudentManagementApp.Data.Context
{
    public class StudentManagementAppDbContext : DbContext
    {
        public StudentManagementAppDbContext(DbContextOptions<StudentManagementAppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await base.SaveChangesAsync(cancellationToken);

                return result;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                throw new DbUpdateConcurrencyException("Concurrency exception occurred.", ex);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(StudentManagementAppDbContext).Assembly);
        }
    }
}