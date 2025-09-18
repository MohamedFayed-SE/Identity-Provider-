using System;
using Identity.Provider.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Provider.Core.TableConfigurations
{
    public class NotificationTableConfiguration : IEntityTypeConfiguration<ClientNotification>
    {
        public void Configure(EntityTypeBuilder<ClientNotification> entity)
        {
            #region Relations
            entity.HasKey(cn => cn.Id);



            entity.HasOne<User>()
                  .WithMany()
                  .HasForeignKey(cn => cn.CreatedBy)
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

            #region Properties
            entity.HasIndex(n => new { n.ClientId, n.NotificationType,n.isSMSConent})
                .IsUnique()
                 .HasFilter("[DeletedAt] IS NULL");

            #endregion;
        }
    }
}
