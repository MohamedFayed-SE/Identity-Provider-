using Identity.Provider.Core.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Collections.Generic;

public class RoleManagerCustomization : RoleManager<Role>
{
    private readonly IRoleStore<Role> _roleStore;

    public RoleManagerCustomization(
        IRoleStore<Role> store,
        IEnumerable<IRoleValidator<Role>> roleValidators,
        ILookupNormalizer keyNormalizer,
        IdentityErrorDescriber errors,
        ILogger<RoleManager<Role>> logger
    ) : base(store, roleValidators, keyNormalizer, errors, logger)
    {
        _roleStore = store;
    }

    public override async Task<IdentityResult> CreateAsync(Role role)
    {
       return await  _roleStore.CreateAsync(role, CancellationToken.None);
    }
    public override async Task<IdentityResult> UpdateAsync(Role role)
    {
        return await _roleStore.UpdateAsync(role, CancellationToken.None);
    }
}
