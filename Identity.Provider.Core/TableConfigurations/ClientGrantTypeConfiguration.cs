using Identity.Provider.Core.Entities.Identity.Client;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Provider.Core.TableConfigurations
{
    public class ClientGrantTypeConfiguration : IEntityTypeConfiguration<ClientGrantType>
    {
        public void Configure(EntityTypeBuilder<ClientGrantType> entity)
        {
            #region Relationships

            entity.HasOne(cgt => cgt.Client)
                  .WithMany(c => c.AllowedGrantTypes)
                  .HasForeignKey(cgt => cgt.ClientId)
                  .IsRequired()
                  .OnDelete(DeleteBehavior.Cascade);
            #endregion

            #region Properties
            entity.HasKey(cgt => cgt.Id);
            entity.Property(cgt => cgt.GrantType)
                  .IsRequired()
                  .HasMaxLength(200);
            #endregion
        }
    }
}