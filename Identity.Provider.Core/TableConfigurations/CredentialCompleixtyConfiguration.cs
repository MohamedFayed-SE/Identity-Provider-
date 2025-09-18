using Identity.Provider.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Provider.Core.TableConfigurations
{
    public class CredentialComplexityConfiguration : IEntityTypeConfiguration<CredentialComplexity>
    {
        public void Configure(EntityTypeBuilder<CredentialComplexity> entity)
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

            //entity.HasMany(a => a.PincodeClients)
            //    .WithOne(c => c.PinCodeComplexity)
            //    .HasForeignKey(a => a.ClientId)
            //    .IsRequired()
            //    .OnDelete(DeleteBehavior.NoAction);

            //entity.HasMany(a => a.PasswordsClients)
            //.WithOne(c => c.PasswordComplexity)
            //.HasForeignKey(a => a.ClientId)
            //.IsRequired()
            //.OnDelete(DeleteBehavior.NoAction);
            #endregion

            #region Properties
            entity.Property(c => c.Name)
                  .IsRequired();

            entity.Property(c => c.MinLength)
                  .IsRequired();

            entity.Property(c => c.RequireLowerCase)
                  .IsRequired();

            entity.Property(c => c.RequireUpperCase)
                  .IsRequired();

            entity.Property(c => c.RequireSpechialCharcter)
                  .IsRequired();

            entity.Property(c => c.RequireDigits)
                  .IsRequired();

            entity.Property(c => c.Regex)
                  .HasMaxLength(500);
            #endregion
        }
    }
}
