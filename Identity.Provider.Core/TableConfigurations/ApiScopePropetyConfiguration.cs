using Identity.Provider.Core.Entities.Identity.Scope;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Provider.Core.TableConfigurations
{
    public class ApiScopePropertyConfiguration : IEntityTypeConfiguration<ApiScopeProperty>
    {
        public void Configure(EntityTypeBuilder<ApiScopeProperty> entity)
        {

            #region Relationships
            entity.HasOne(asp => asp.ApiScope)
                  .WithMany(s => s.ApiScopeProperties)
                  .HasForeignKey(asp => asp.ApiScopeId)
                  .OnDelete(DeleteBehavior.Cascade);

            #endregion


            #region Properties
            entity.HasKey(asp => asp.Id);
            entity.Property(asp => asp.Key)
                  .IsRequired()
                  .HasMaxLength(200);

            entity.Property(asp => asp.Value)
                  .IsRequired()
                  .HasMaxLength(200);

            entity.Property(asp => asp.ApiScopeId)
                  .IsRequired();
            #endregion

           
        }
    }
}