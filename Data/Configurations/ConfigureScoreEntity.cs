using DNUniversalSchool.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DNUniversalSchool.Data.Configurations
{
    public class ConfigureScoreEntity : IEntityTypeConfiguration<Score>
    {
        public void Configure(EntityTypeBuilder<Score> builder)
        {
            // Primary Key
            builder.HasKey(s => s.ScoreId);

            // Properties
            builder.Property(s => s.EvaluationType)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(s => s.Value)
                     .IsRequired()
                     .HasColumnType("decimal(5, 2)");

            builder.Property(s => s.Date)
                    .IsRequired()
                    .HasDefaultValueSql("GETDATE()");

            builder.Property(s => s.Period)
                    .HasMaxLength(20);

            builder.Property(s => s.Observations)
                    .HasMaxLength(200);

            // Indexes
            builder.HasIndex(s => new { s.StudentId, s.CourseId })
                     .HasDatabaseName("IX_Score_Student_Course");

            builder.HasIndex(s => s.StudentId)
                        .HasDatabaseName("IX_Score_StudentId");

            builder.HasIndex(s => s.CourseId)
                        .HasDatabaseName("IX_Score_CourseId");

            builder.HasIndex(s => s.Date)
                        .HasDatabaseName("IX_Score_Date");

            // Relationships
            builder.HasOne(s => s.Student)
                   .WithMany(st => st.Scores)
                   .HasForeignKey(s => s.StudentId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(s => s.Course)
                     .WithMany(c => c.Scores)
                     .HasForeignKey(s => s.CourseId)
                     .OnDelete(DeleteBehavior.Restrict);

            // Method deprecated
            //builder.HasCheckConstraint()
            //    .HasName("CK_Score_Value_Range")
            //    .HasCheckConstraint("Value >= 0 AND Value <= 100");
        }
    }
}
