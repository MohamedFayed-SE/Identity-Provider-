using Identity.Provider.Core.Entities.Identity.Client;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Provider.Core.TableConfigurations
{
    public class ClientCorsOriginConfiguration : IEntityTypeConfiguration<ClientCorsOrigin>
    {
        public void Configure(EntityTypeBuilder<ClientCorsOrigin> entity)
        {
            #region Relationships

            entity.HasOne(cco => cco.Client)
                  .WithMany(c => c.AllowedCorsOrigins)
                  .HasForeignKey(cco => cco.ClientId)
                  .OnDelete(DeleteBehavior.NoAction);
            #endregion

            #region Properties
            entity.HasKey(cco => cco.Id);
            entity.Property(cco => cco.Origin).IsRequired();
            entity.Property(cco => cco.ClientId).IsRequired();
            #endregion

        }
    }
}