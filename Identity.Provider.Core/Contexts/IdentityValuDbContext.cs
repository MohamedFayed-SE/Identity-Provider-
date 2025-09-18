using System.Linq.Expressions;
using System.Reflection.Emit;
using System.Security.Claims;
using Identity.Provider.Core.Common;

//
//
using Identity.Provider.Core.Entities;
using Identity.Provider.Core.Entities.Identity.Client;
using Identity.Provider.Core.Entities.Identity.Scope;
using Identity.Provider.Core.Extensions;
using Identity.Provider.Core.Interfaces;
using Identity.Provider.Core.TableConfigurations;
using Identity.Provider.Core.Utility;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
//Duende.IdentityServer.EntityFramework.Entities.ClientClaim;
namespace Identity.Provider.Core.Contexts
{
    public  partial class IdentityValuDbContext : IdentityDbContext<User, Role, string>
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public IdentityValuDbContext(DbContextOptions<IdentityValuDbContext> options, IHttpContextAccessor httpContextAccessor)
            : base(options)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<UserOTP> UsersOTP { get; set; }
        public DbSet<UserDevice> UserDevices { get; set; }
        public DbSet<Policy> Policies { get; set; } 
        public DbSet<Entities.Action> Actions { get; set; }
        public DbSet<PolicyAction> PolicyActions { get; set; }
        public DbSet<CredentialComplexity> PasswordComplexities { get; set; }
        public DbSet<UserCredential> UserCredentials { get; set; }   
        
        public DbSet<ClientNotification> Notifications { get; set; }
        public DbSet<Logger> Loggers { get; set; }
        public DbSet<Client> Clients { get; set; }

        public DbSet<IdentityRoleClaim<string>> RoleClaims { get; set; }
        public DbSet<ClientClaim> ClientClaims { get; set; }

        public DbSet<ClientScope> ClientScopes { get; set; }
        public DbSet<ScopeClaim> ApiScopeClaims { get; set; }
        public DbSet<ApiScope> ApiScopes { get; set; }




        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.AppendGlobalQueryFilter<ISoftDelete<string>>(x => string.IsNullOrWhiteSpace(x.DeletedBy));

            #region Rename Identity tables
            

            builder.Entity<IdentityUserRole<string>>(entity =>
            {
                entity.ToTable("UserRoles");
                entity.HasKey(r => new { r.UserId, r.RoleId });
            });

            builder.Entity<IdentityUserClaim<string>>(entity =>
            {
                entity.ToTable("ScopeClaims");
            });

            builder.Entity<IdentityUserLogin<string>>(entity =>
            {
                entity.ToTable("UserLogins");
                entity.HasKey(login => new { login.LoginProvider, login.ProviderKey });
            });

            builder.Entity<IdentityRoleClaim<string>>(entity =>
            {
                entity.ToTable("RoleClaims");
            });

            builder.Entity<IdentityUserToken<string>>(entity =>
            {

                entity.ToTable("UserTokens");
                entity.HasKey(token => new { token.UserId, token.LoginProvider, token.Name });
            });
            
            #endregion;

          
           
            builder.Entity<UserOTP>()
                .HasIndex(s=>new {s.UserId ,s.ValidTo})
                .IsUnique();

            builder.ApplyConfiguration(new LoggerConfiguration());
            builder.ApplyConfiguration(new ClientConfiguration());
            builder.ApplyConfiguration(new ClientClaimConfiguration());
            builder.ApplyConfiguration(new ClientCorsOriginConfiguration());
            builder.ApplyConfiguration(new ClientNotificationConfiguration());
            builder.ApplyConfiguration(new ClientGrantTypeConfiguration());
            builder.ApplyConfiguration(new ClientScopeConfiguration());
            builder.ApplyConfiguration(new ApiScopePropertyConfiguration());
            builder.ApplyConfiguration(new ScopeClaimConfiguration());
            builder.ApplyConfiguration(new ActionConfiguration());
            builder.ApplyConfiguration(new CredentialComplexityConfiguration());
            builder.ApplyConfiguration(new ApiScopeConfiguration());
            builder.ApplyConfiguration(new PolicyConfiguration());
            builder.ApplyConfiguration(new PolicyActionConfiguration());
            builder.ApplyConfiguration(new RoleConfiguration());
            builder.ApplyConfiguration(new UserConfiguration());
            builder.ApplyConfiguration(new NotificationTableConfiguration());

        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
           
            base.OnConfiguring(optionsBuilder);
        }
        public override int SaveChanges()
        {
            SetLogFields();
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            SetLogFields();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void SetLogFields()
        {
            var userId = GetCurrentUserId();

            var entries = ChangeTracker.Entries();

            foreach (var entry in entries)
            {
                if (entry.Entity is IAuditableEntity<string> auditEntity)
                {
                    switch (entry.State)
                    {
                        case EntityState.Added:
                            auditEntity.CreatedAt = DateTime.Now;
                            if(entry.Entity is not User)
                                auditEntity.CreatedBy = GetCurrentUserId();
                            break;
                        case EntityState.Modified:
                            auditEntity.UpdatedAt = DateTime.Now;
                            if (entry.Entity is not User)
                                auditEntity.UpdatedBy = GetCurrentUserId();
                            
                            break;
                        case EntityState.Deleted:
                            if (entry.Entity is ISoftDelete<string?> deleteEntity)
                            {
                                if (entry.State == EntityState.Deleted)
                                {
                                    entry.State = EntityState.Modified;
                                    deleteEntity.DeletedAt = DateTime.Now;
                                    deleteEntity.DeletedBy = GetCurrentUserId();
                                }
                            }
                            break;
                    }
                }
               
                }

            }
        

        private string GetCurrentUserId()
        {
           
            var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(StringConstants.ClaimType.UserId);
            return userId ?? string.Empty;
           
        }
       

    }
}
