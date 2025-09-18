using Identity.Provider.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Provider.Core.TableConfigurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> entity)
        {
            entity.HasKey(c => c.Id);
            entity.ToTable("Users");

            //// 🔹 CreatedBy
            //entity.HasOne(u => u.CreatedBy)    // navigation property in User class
            //    .WithMany()
            //    .HasForeignKey(u => u.CreatedAt)
            //    .OnDelete(DeleteBehavior.NoAction);

            //// 🔹 UpdatedBy
            //entity.HasOne(u => u.UpdatedByUser)
            //    .WithMany()
            //    .HasForeignKey(u => u.UpdatedBy)
            //    .OnDelete(DeleteBehavior.NoAction);

            //// 🔹 DeletedBy
            //entity.HasOne(u => u.DeletedByUser)
            //    .WithMany()
            //    .HasForeignKey(u => u.DeletedBy)
            //    .OnDelete(DeleteBehavior.NoAction);

            // 🔹 Client (no cascade delete)
            entity.HasOne(u => u.Client)
                .WithMany()
                .HasForeignKey(u => u.ClientId)
                .OnDelete(DeleteBehavior.NoAction);

            #region Properties
            entity.Property(u => u.PasswordHash).IsRequired(false);
            entity.Property(u => u.FirstName).IsRequired(false);
            entity.Property(u => u.LastName).IsRequired(false);
            entity.Property(u => u.Status).IsRequired();
            entity.Property(u => u.UserType).IsRequired();
            entity.Property(u => u.PinCode).IsRequired(false);
            entity.Property(u => u.PasswordLockedCount).IsRequired();
            entity.Property(u => u.PinLockedCount).IsRequired();
            entity.Property(u => u.PinAccessFailedCount).IsRequired();
            entity.Property(u => u.ExpireAt).IsRequired(false);
            entity.Property(u => u.BiometricKey).HasMaxLength(256);
            entity.Property(u => u.DeviceId).HasMaxLength(100);
            entity.Property(u => u.OperatingSystem).HasMaxLength(50);
            entity.Property(u => u.Location).HasMaxLength(200);
            entity.Property(u => u.TwoFactorLoginExpireAt).IsRequired(false);
            entity.Property(u => u.TwoFactorScopeExpireAt).IsRequired(false);
            entity.Property(u => u.LastLoginDate).IsRequired(false);
            entity.Property(u => u.DeletedAt).IsRequired(false);
            entity.Property(u => u.CreatedAt).IsRequired(false);
            entity.Property(u => u.CreatedBy).IsRequired(false);
            entity.Property(u => u.UpdatedAt).IsRequired(false);

            // 🔹 Indexes
            entity.HasIndex(u => u.UserName).IsUnique(false);
            entity.HasIndex(u => new { u.Email, u.ClientId }).IsUnique();
            entity.HasIndex(u => new { u.UserName, u.ClientId }).IsUnique();
            entity.HasIndex(u => new { u.PhoneNumber, u.ClientId }).IsUnique();
            #endregion
        }
    }
}
