using Identity.Provider.Core.Entities.Identity.Client;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Provider.Core.TableConfigurations
{
    public class ClientScopeConfiguration : IEntityTypeConfiguration<ClientScope>
    {
        public void Configure(EntityTypeBuilder<ClientScope> entity)
        {


            #region Relationships

            entity.HasOne(cs => cs.Client)
                  .WithMany(c => c.ClientScopes)
                  .HasForeignKey(cs => cs.ClientId)
                  .OnDelete(DeleteBehavior.Cascade);
            #endregion

            #region Properties
            entity.HasKey(cs => cs.Id);
            entity.Property(cs => cs.Scope).IsRequired();
            entity.Property(cs => cs.ClientId).IsRequired();
            #endregion

        }
    }
}