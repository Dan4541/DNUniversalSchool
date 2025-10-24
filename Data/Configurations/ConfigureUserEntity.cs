using DNUniversalSchool.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DNUniversalSchool.Data.Configurations
{
    public class ConfigureUserEntity : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            // Primary Key
            builder.HasKey(u => u.UserId);

            // Properties
            builder.Property(u => u.UserName)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(u => u.FullName)
                     .IsRequired()
                     .HasMaxLength(100);

            builder.Property(u => u.Email)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(u => u.Password)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(u => u.Role)
                   .IsRequired()
                   .HasMaxLength(20);

            builder.Property(u => u.CreatedAt)
                   .IsRequired()
                   .HasDefaultValueSql("GETDATE()");

            builder.Property(u => u.IsActive)
                   .IsRequired()
                   .HasDefaultValue(true);

            // Indexes
            builder.HasIndex(u => u.UserName)
                   .IsUnique()
                   .HasDatabaseName("IX_User_UserName");
            builder.HasIndex(u => u.Email)
                   .IsUnique()
                   .HasDatabaseName("IX_User_Email");

            // Relationships
            builder.HasOne(u => u.Professor)
                   .WithOne(p => p.User)
                   .HasForeignKey<Professor>(p => p.UserId)
                   .OnDelete(DeleteBehavior.Cascade);
        }

        private string HashPassword(string password)
        {
            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                var HashBytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(HashBytes);
            }
        }
    }
}
