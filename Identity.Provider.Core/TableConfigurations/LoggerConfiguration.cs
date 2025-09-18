using Identity.Provider.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Provider.Core.TableConfigurations
{
    public class LoggerConfiguration : IEntityTypeConfiguration<Logger>
    {
        public void Configure(EntityTypeBuilder<Logger> builder)
        {
            builder.ToTable(nameof(Logger));
            builder.HasKey(x => x.Id);

            builder.HasOne(l => l.Client)
                .WithMany()
                .HasForeignKey(l => l.ClientId)
                .IsRequired();

            builder.HasOne(l => l.Scope)
                .WithMany()
                .HasForeignKey(l => l.ScopeId)
            .IsRequired();

            builder.Property(e => e.ScopeClaims)
             .HasMaxLength(int.MaxValue)
             .IsRequired(false);

            builder.Property(e => e.Request)
                  .HasMaxLength(int.MaxValue)
                  .IsRequired(false);

            builder.Property(e => e.Response)
                  .HasMaxLength(int.MaxValue)
                  .IsRequired(false);

            builder.Property(e => e.Message)
                  .HasMaxLength(int.MaxValue)
                  .IsRequired(false);

            builder.HasIndex(l => l.ClientId).IsUnique(false).IsClustered(false);
            builder.HasIndex(l => l.ScopeId).IsUnique(false).IsClustered(false);
        }
    }
}
