using Identity.Provider.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Provider.Core.TableConfigurations
{
    public class PolicyConfiguration : IEntityTypeConfiguration<Policy>
    {
        public void Configure(EntityTypeBuilder<Policy> entity)
        {
            #region Relations
            entity.HasKey(p => p.Id);


            entity.HasOne<User>()
                  .WithMany()
                  .HasForeignKey(p => p.CreatedBy)
                  .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne<User>()
                  .WithMany()
                  .HasForeignKey(p => p.UpdatedBy)
                  .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne<User>()
                  .WithMany()
                  .HasForeignKey(p => p.DeletedBy)
                  .OnDelete(DeleteBehavior.NoAction);


            entity.HasMany(p => p.PolicyActions)
                  .WithOne(c => c.Policy)
                  .HasForeignKey(pa => pa.PolicyId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(p => p.Clients)
                .WithOne(c => c.Policy)
                .HasForeignKey(p => p.PolicyId)
                .OnDelete(DeleteBehavior.NoAction);


            #endregion


            entity.Property(p => p.Name).IsRequired().HasMaxLength(200);
        }
    }
}