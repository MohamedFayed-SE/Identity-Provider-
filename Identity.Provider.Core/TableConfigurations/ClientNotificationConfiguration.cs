using Identity.Provider.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Provider.Core.TableConfigurations
{
    public class ClientNotificationConfiguration : IEntityTypeConfiguration<ClientNotification>
    {
        public void Configure(EntityTypeBuilder<ClientNotification> entity)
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

            entity.HasOne(n => n.Client)
                  .WithMany(c => c.ClientNotifications)
                  .HasForeignKey(n => n.ClientId)
                  .OnDelete(DeleteBehavior.NoAction);
            #endregion

            #region Properties
            entity.Property(c => c.Sender)
                  .IsRequired();


            entity.Property(c => c.NotificationType)
                  .IsRequired();

            entity.Property(c => c.UseArConent)
                  .IsRequired();
            #endregion
        }
    }
}
