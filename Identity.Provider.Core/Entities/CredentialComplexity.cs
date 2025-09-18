using Identity.Provider.Core.Common;
using Identity.Provider.Core.Entities.Identity.Client;

namespace Identity.Provider.Core.Entities
{
    public class CredentialComplexity : BaseAuditableEntity<int, string>
    {
        public string Name { get; set; } = null!;
        public int MinLength { get; set; }
        public bool RequireLowerCase { get; set; }
        public bool RequireUpperCase { get; set; }
        public bool RequireSpechialCharcter { get; set; }
        public bool RequireDigits { get; set; }
        public string? Regex { get; set; }
       

    }
}
