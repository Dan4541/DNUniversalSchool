using DNUniversalSchool.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DNUniversalSchool.Data.Configurations
{
    public class ConfigureStudentEntity : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            // Primary Key
            builder.HasKey(s => s.StudentId);

            // Properties
            builder.Property(s => s.Code)
                   .IsRequired()
                   .HasMaxLength(20);

            builder.Property(s => s.Name)
                     .IsRequired()
                     .HasMaxLength(50);

            builder.Property(s => s.Lastname)
                            .IsRequired()
                            .HasMaxLength(50);

            builder.Property(s => s.BirthDate)
                            .IsRequired()
                            .HasColumnType("date");

            builder.Property(s => s.Gender)
                            .IsRequired()
                            .HasMaxLength(10);

            builder.Property(s => s.Address)
                            .IsRequired()
                            .HasMaxLength(200);

            builder.Property(s => s.Phone)
                            .IsRequired()
                            .HasMaxLength(15);

            builder.Property(s => s.Email)
                            .IsRequired()
                            .HasMaxLength(100);

            builder.Property(s => s.GuardianName)
                            .IsRequired()
                            .HasMaxLength(100);

            builder.Property(s => s.GuardianPhone)
                            .IsRequired()
                            .HasMaxLength(15);

            builder.Property(s => s.EnrollmentDate)
                            .IsRequired()
                            .HasDefaultValueSql("GETDATE()");

            builder.Property(s => s.IsActive)
                            .IsRequired()
                            .HasDefaultValue(true);

            // Indexes
            builder.HasIndex(s => s.Code)
                   .IsUnique()
                   .HasDatabaseName("IX_Student_Code");

            builder.HasIndex(s => s.Email)
                     .IsUnique()
                     .HasDatabaseName("IX_Student_Email");

            // Relationships
            builder.HasMany(s => s.Enrollments)
                   .WithOne(e => e.Student)
                   .HasForeignKey(e => e.StudentId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(s => s.Scores)
                     .WithOne(sc => sc.Student)
                     .HasForeignKey(sc => sc.StudentId)
                     .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
