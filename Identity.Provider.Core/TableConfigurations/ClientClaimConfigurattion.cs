using Identity.Provider.Core.Entities.Identity.Client;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Provider.Core.TableConfigurations
{
    public class ClientClaimConfiguration : IEntityTypeConfiguration<ClientClaim>
    {
        public void Configure(EntityTypeBuilder<ClientClaim> entity)
        {

            #region Relationships

            entity.HasOne(cc => cc.Client)
                  .WithMany(c => c.Claims)
                  .HasForeignKey(cc => cc.ClientId)
                  .OnDelete(DeleteBehavior.Cascade);
            #endregion

            #region Properties
            entity.HasKey(cc => cc.Id);
            entity.Property(cc => cc.Type).IsRequired();
            entity.Property(cc => cc.Value).IsRequired();
            entity.Property(cc => cc.ClientId).IsRequired();
            #endregion


        }
    }
}