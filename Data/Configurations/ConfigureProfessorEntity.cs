using DNUniversalSchool.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DNUniversalSchool.Data.Configurations
{
    public class ConfigureProfessorEntity : IEntityTypeConfiguration<Professor>
    {
        public void Configure(EntityTypeBuilder<Professor> builder)
        {
            // Primary Key
            builder.HasKey(p => p.Code);

            // Properties
            builder.Property(p => p.Code)
                   .IsRequired()
                   .HasMaxLength(20);

            builder.Property(p => p.Name)
                     .IsRequired()
                     .HasMaxLength(50);

            builder.Property(p => p.LastName)
                        .IsRequired()
                        .HasMaxLength(50);

            builder.Property(p => p.Email)
                        .IsRequired()
                        .HasMaxLength(100);

            builder.Property(p => p.Phone)
                        .HasMaxLength(15);

            builder.Property(p => p.Department)
                        .IsRequired()
                        .HasMaxLength(100);

            builder.Property(p => p.HiringDate)
                        .IsRequired()
                        .HasDefaultValueSql("GETDATE()");

            builder.Property(p => p.IsActive)
                        .IsRequired()
                        .HasDefaultValue(true);

            // Indexes
            builder.HasIndex(p => p.Email)
                   .IsUnique()
                   .HasDatabaseName("IX_Professor_Email");

            builder.HasIndex(p => p.Code)
                   .IsUnique()
                   .HasDatabaseName("IX_Professor_Code");

            // Relationships
            builder.HasMany(p => p.Courses)
                   .WithOne(c => c.Professor)
                   .HasForeignKey(c => c.ProfessorId)
                   .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
