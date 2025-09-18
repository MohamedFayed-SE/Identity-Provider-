using Identity.Provider.Core.Entities.Identity.Scope;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Provider.Core.TableConfigurations
{
    public class ScopeClaimConfiguration : IEntityTypeConfiguration<ScopeClaim>
    {
        public void Configure(EntityTypeBuilder<ScopeClaim> entity)
        {


            entity.HasKey(sc => sc.Id);
            entity.Property(sc => sc.Type)
                  .IsRequired()
                  .HasMaxLength(200);
            entity.Property(sc => sc.ApiScopeId)
                  .IsRequired();
            entity.HasOne(sc => sc.ApiScope)
                  .WithMany(s => s.ScopeClaims)
                  .HasForeignKey(sc => sc.ApiScopeId)
                  .OnDelete(DeleteBehavior.NoAction);
        }
    }
}