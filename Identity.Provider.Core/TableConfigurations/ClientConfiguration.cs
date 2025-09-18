using Identity.Provider.Core.Entities;
using Identity.Provider.Core.Entities.Identity.Client;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Provider.Core.TableConfigurations
{
    public class ClientConfiguration : IEntityTypeConfiguration<Client>
    {
        public void Configure(EntityTypeBuilder<Client> entity)
        {

            #region Relations
            entity.HasKey(c => c.Id);

            entity.HasOne<User>()
            .WithMany()
            .HasForeignKey(c => c.CreatedBy)
            .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne<User>()
             .WithMany()
            .HasForeignKey(c => c.UpdatedBy)
            .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne<User>()
             .WithMany()
            .HasForeignKey(c => c.DeletedBy)
            .OnDelete(DeleteBehavior.NoAction);

            entity.HasMany(c => c.AllowedGrantTypes)
                .WithOne(a => a.Client)
                .HasForeignKey(a => a.ClientId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(c => c.ClientScopes)
                  .WithOne(s => s.Client)
                  .HasForeignKey(s => s.ClientId)
                  .OnDelete(DeleteBehavior.NoAction);

            entity.HasMany(c => c.Claims)
                  .WithOne(cl => cl.Client)
                  .HasForeignKey(cl => cl.ClientId)
                  .IsRequired()
                  .OnDelete(DeleteBehavior.NoAction);

            entity.HasMany(c => c.AllowedCorsOrigins)
                  .WithOne(a => a.Client)
                  .HasForeignKey(a => a.ClientId)
                  .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(c => c.Policy)
                  .WithMany(p => p.Clients)
                  .HasForeignKey(c => c.PolicyId)
                  .IsRequired(false)
                  .OnDelete(DeleteBehavior.NoAction);

                 // entity.HasOne<CredentialComplexity>()
                 //.WithOne(c => c.)
                 //.HasForeignKey(c => c.PinCodeComplexityId)
                 //.IsRequired(false) // Allow null if a client does not use a pin complexity
                 //.OnDelete(DeleteBehavior.NoAction);

            entity.HasMany(c => c.ClientNotifications)
                .WithOne(n => n.Client)
                .HasForeignKey(n => n.ClientId)
                .IsRequired()
                .OnDelete(DeleteBehavior.NoAction);

            #endregion;
            // Required fields
            entity.Property(c => c.ClientId).IsRequired();
            entity.HasIndex(c => c.ClientId).
                IsUnique().HasFilter("[ClientId] IS NOT NULL");
            entity.HasIndex(c => new { c.ClientName ,c.ClientId}).IsUnique();
            entity.Property(c => c.ClientName).IsRequired();
            entity.Property(c => c.TwoFactorEnabled).IsRequired();

            // Optional fields
            entity.Property(c => c.Description).HasMaxLength(1000);
            entity.Property(c => c.ClientUri).HasMaxLength(1000);
            entity.Property(c => c.Identifier).IsRequired();
            entity.Property(c => c.AllowOfflineAccess).HasDefaultValue(false);
            entity.Property(c => c.EnablePinCode).HasDefaultValue(false);
            entity.Property(c => c.EnablePassword).HasDefaultValue(false);
            entity.Property(c => c.EnableDefaultCredential).HasDefaultValue(false);
            entity.Property(c => c.AllowMultipleSessions).HasDefaultValue(false);
            entity.Property(c => c.AllowSelfUserUnlock).HasDefaultValue(false);
            entity.Property(c => c.EnableBiometric).HasDefaultValue(false);
            entity.Property(c => c.EnableDeviceBinding).HasDefaultValue(false);
            entity.Property(c => c.AutoSignIn).HasDefaultValue(false);
        }


    }

}
