using DNUniversalSchool.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DNUniversalSchool.Data.Configurations
{
    public class ConfigureClassScheduleEntity : IEntityTypeConfiguration<ClassSchedule>
    {
        public void Configure(EntityTypeBuilder<ClassSchedule> builder)
        {
            builder.HasKey(cs => cs.ClassScheduleId);

            // Properties
            builder.Property(cs => cs.Day)
                   .IsRequired()
                   .HasMaxLength(20);

            builder.Property(cs => cs.StartTime)
                     .IsRequired()
                        .HasColumnType("time");

            builder.Property(cs => cs.EndTime)
                        .IsRequired()
                            .HasColumnType("time");
            
            builder.Property(cs => cs.Classroom)
                        .IsRequired()
                        .HasMaxLength(20);

            builder.Property(cs => cs.Period)
                        .HasMaxLength(20);

            builder.Property(cs => cs.IsActive)
                        .IsRequired()
                        .HasDefaultValue(true);

            // Indices
            builder.HasIndex(cs => new {cs.CourseId, cs.Day})
                     .HasDatabaseName("IX_ClassSchedule_Course_Day");

            builder.HasIndex(sc => sc.Classroom)
                        .HasDatabaseName("IX_ClassSchedule_Classroom");

            // Relationships
            builder.HasOne(cs => cs.Course)
                    .WithMany(c => c.ClassSchedules)
                    .HasForeignKey(cs => cs.CourseId)
                    .OnDelete(DeleteBehavior.Cascade);

            //builder.HasCheckConstraint("CK_ClassSchedule_EndTime_Greater_StartTime",
            //    "[EndTime] > [StartTime]");

        }
    }
}
