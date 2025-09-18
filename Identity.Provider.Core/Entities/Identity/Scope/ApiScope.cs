using Identity.Provider.Core.Common;

namespace Identity.Provider.Core.Entities.Identity.Scope
{
    public class ApiScope : BaseAuditableEntity<int, string>
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string DisplayName { get; set; }
        public string Description { get; set; }

        public List<ScopeClaim> ScopeClaims { get; set; }
        public List<ApiScopeProperty> ApiScopeProperties { get; set; }

    }
}
