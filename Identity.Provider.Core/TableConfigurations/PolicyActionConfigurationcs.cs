using Identity.Provider.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Provider.Core.TableConfigurations
{
    public class PolicyActionConfiguration : IEntityTypeConfiguration<PolicyAction>
    {
        public void Configure(EntityTypeBuilder<PolicyAction> entity)
        {
            #region Relations
            entity.HasKey(pa => pa.Id);


            entity.HasOne(pa => pa.Policy)
                  .WithMany(p => p.PolicyActions)
                  .HasForeignKey(pa => pa.PolicyId)
                  .OnDelete(DeleteBehavior.Cascade);


            entity.HasOne(pa => pa.Action)
                  .WithMany(p => p.PolicyActions)
                  .HasForeignKey(pa => pa.ActionId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne<User>()
                  .WithMany()
                  .HasForeignKey(pa => pa.CreatedBy)
                  .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne<User>()
                  .WithMany()
                  .HasForeignKey(pa => pa.UpdatedBy)
                  .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne<User>()
                  .WithMany()
                  .HasForeignKey(pa => pa.DeletedBy)
                  .OnDelete(DeleteBehavior.NoAction);
            #endregion


            entity.Property(pa => pa.ActionOrder).IsRequired();
            entity.Property(pa => pa.ActionId).IsRequired();
            entity.Property(pa => pa.PolicyId).IsRequired();
        }
    }
}