using Identity.Provider.Core.Entities;
using Identity.Provider.Core.Entities.Identity.Scope;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Provider.Core.TableConfigurations
{
    public class ApiScopeConfiguration : IEntityTypeConfiguration<ApiScope>
    {
        public void Configure(EntityTypeBuilder<ApiScope> entity)
        {
            #region Relations
            entity.HasKey(a => a.Id);

            entity.HasOne<User>()
                  .WithMany()
                  .HasForeignKey(a => a.CreatedBy)
                  .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne<User>()
                  .WithMany()
                  .HasForeignKey(a => a.UpdatedBy)
                  .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne<User>()
                  .WithMany()
                  .HasForeignKey(a => a.DeletedBy)
                  .OnDelete(DeleteBehavior.NoAction);

            entity.HasMany(a => a.ScopeClaims)
                  .WithOne(sc => sc.ApiScope)
                  .HasForeignKey(sc => sc.ApiScopeId)
                  .OnDelete(DeleteBehavior.Cascade);


            entity.HasMany(a => a.ApiScopeProperties)
                  .WithOne(ap=>ap.ApiScope)
                  .HasForeignKey(ap => ap.ApiScopeId)
                  .OnDelete(DeleteBehavior.Cascade);
            #endregion

            #region Properties
            entity.Property(a => a.Name)
                  .IsRequired()
                  .HasMaxLength(200);

            entity.Property(a => a.DisplayName)
                  .HasMaxLength(200);

            entity.Property(a => a.Description)
                  .HasMaxLength(500);
            #endregion
        }
    }
}
