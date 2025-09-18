using Identity.Provider.Core.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> entity)
    {

        entity.ToTable(name: "Roles");
        #region Relations
        entity.HasKey(r => r.Id); 

       
        entity.HasOne(r => r.Client)
              .WithMany()
              .HasForeignKey(r => r.ClientId)
              .OnDelete(DeleteBehavior.NoAction);


        //entity.HasOne<User>()
        //      .WithMany()
        //      .HasForeignKey(r => r.UserId)
        //      .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne<User>()
              .WithMany()
              .HasForeignKey(r => r.CreatedBy)
              .OnDelete(DeleteBehavior.NoAction);

        entity.HasOne<User>()
              .WithMany()
              .HasForeignKey(r => r.UpdatedBy)
              .OnDelete(DeleteBehavior.NoAction);

        entity.HasOne<User>()
              .WithMany()
              .HasForeignKey(r => r.DeletedBy)
              .OnDelete(DeleteBehavior.NoAction);
       
        #endregion

        #region Properties
        
        entity.Property(r => r.Name)
              .IsRequired();

        entity.Property(r => r.CreatedAt)
              .IsRequired(false);

        entity.Property(r => r.UpdatedAt)
              .IsRequired(false);

        entity.Property(r => r.DeletedAt)
              .IsRequired(false);

       

        entity.HasIndex(r => new { r.Name, r.ClientId })
            .IsUnique()
              .HasFilter("[DeletedAt] IS NULL");


        #endregion
    }
}