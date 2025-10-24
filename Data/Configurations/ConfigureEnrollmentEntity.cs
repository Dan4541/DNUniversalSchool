using DNUniversalSchool.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DNUniversalSchool.Data.Configurations
{
    public class ConfigureEnrollmentEntity : IEntityTypeConfiguration<Enrollment>
    {
        public void Configure(EntityTypeBuilder<Enrollment> builder)
        {
            builder.HasKey(e => e.EnrollmentId);

            builder.Property(e => e.EnrollmentDate)
                   .IsRequired()
                   .HasDefaultValueSql("GETDATE()");

            builder.Property(e => e.Period)
                     .IsRequired()
                     .HasMaxLength(20);

            builder.Property(e => e.IsActive)
                     .IsRequired()
                     .HasDefaultValue(true);

            // Indices compuestos para mejorar consultas
            builder.HasIndex(e => new { e.StudentId, e.CourseId, e.Period })
                   .IsUnique()
                   .HasDatabaseName("IX_Enrollment_Student_Course_Period");

            builder.HasIndex(e => e.StudentId)
                   .HasDatabaseName("IX_Enrollment_StudentId");

            builder.HasIndex(e => e.CourseId)
                     .HasDatabaseName("IX_Enrollment_CourseId");

            // Relationships
            builder.HasOne(e => e.Student)
                   .WithMany(s => s.Enrollments)
                   .HasForeignKey(e => e.StudentId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(e => e.Course)
                     .WithMany(c => c.Enrollments)
                     .HasForeignKey(e => e.CourseId)
                     .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
