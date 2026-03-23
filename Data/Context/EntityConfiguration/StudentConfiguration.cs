using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentManagementApp.Data.Entities;

namespace StudentManagementApp.Data.Context.EntityConfiguration
{
    public class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.HasKey(s => s.Id);
            builder.Property(s => s.Id).ValueGeneratedOnAdd();
            builder.Property(s => s.FullName).HasMaxLength(100);
            builder.Property(s => s.Email).HasMaxLength(150);
            builder.HasIndex(s => s.Email).IsUnique();
            // Add more configurations as needed for other properties
        }
    }
}