using DNUniversalSchool.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DNUniversalSchool.Data.Configurations
{
    public class ConfigureCourseEntity : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            // Primary Key
            builder.HasKey(c => c.CourseId);

            // Properties
            builder.Property(c => c.Code)
                   .IsRequired()
                   .HasMaxLength(20);

            builder.Property(c => c.Name)
                     .IsRequired()
                     .HasMaxLength(100);

            builder.Property(c => c.Description)
                        .IsRequired()
                        .HasMaxLength(500);

            builder.Property(c => c.Credits)
                        .IsRequired();

            builder.Property(c => c.Level)
                        .IsRequired()
                        .HasMaxLength(50);

            builder.Property(c => c.Grade)
                        .IsRequired()
                        .HasMaxLength(10);

            builder.Property(c => c.IsActive)
                        .IsRequired()
                        .HasDefaultValue(true);

            // Indexes
            builder.HasIndex(c => c.Code)
                   .IsUnique()
                     .HasDatabaseName("IX_Course_Code");

            builder.HasIndex(c => c.ProfessorId)
                     .HasDatabaseName("IX_Course_ProfessorId");

            // Relationships
            builder.HasOne(c => c.Professor)
                   .WithMany(p => p.Courses)
                   .HasForeignKey(c => c.ProfessorId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(c => c.Enrollments)
                   .WithOne(e => e.Course)
                   .HasForeignKey(e => e.CourseId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(c => c.Scores)
                     .WithOne(s => s.Course)
                     .HasForeignKey(s => s.CourseId)
                     .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(c => c.ClassSchedules)
                        .WithOne(cs => cs.Course)
                        .HasForeignKey(cs => cs.CourseId)
                        .OnDelete(DeleteBehavior.Cascade);


        }
    }
}
