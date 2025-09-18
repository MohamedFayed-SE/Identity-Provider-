using Identity.Provider.Core.Common;

namespace Identity.Provider.Core.Entities.Identity.Scope
{
    public class ScopeClaim : IEntity<int>
    {
        public int Id { get; set; }
        public string Type { get; set; }
        public int ApiScopeId { get; set; }
        public ApiScope ApiScope { get; set; }
    }
}
