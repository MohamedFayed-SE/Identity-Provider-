using Identity.Provider.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Identity.Provider.Core.TableConfigurations
{
    public class ActionConfiguration : IEntityTypeConfiguration<Identity.Provider.Core.Entities.Action>
    {
        public void Configure(EntityTypeBuilder<Identity.Provider.Core.Entities.Action> entity)
        {

            #region Relations
            entity.HasKey(c => c.Id);

            entity.HasOne<User>()
            .WithMany()
            .HasForeignKey(c => c.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne<User>()
             .WithMany()
            .HasForeignKey(c => c.UpdatedBy)
            .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<User>()
             .WithMany()
            .HasForeignKey(c => c.DeletedBy)
            .OnDelete(DeleteBehavior.Restrict);



            #endregion;
            // Required fields
            entity.HasKey(a => a.Id);
            entity.Property(a => a.Name)
                  .IsRequired()
                  .HasMaxLength(200);

            entity.Property(a => a.DurationInMinutes).IsRequired();
            entity.Property(a => a.NumberOfAttempedFailed).IsRequired();
            entity.Property(a => a.ChangeStatus).IsRequired();

            entity.HasMany(a => a.PolicyActions)
                  .WithOne(pa => pa.Action)
                  .HasForeignKey(pa => pa.ActionId)
                  .OnDelete(DeleteBehavior.Cascade);
        }
    }

}
