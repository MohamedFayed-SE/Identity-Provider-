using Identity.Provider.Core.Common;
using Identity.Provider.Core.Entities.Identity.Client;

namespace Identity.Provider.Core.Entities
{
    public class Policy : BaseAuditableEntity<int, string>
    {
        public string Name { get; set; } = null!;

        public ICollection<Client> Clients { get; set; } = new HashSet<Client>();

        public ICollection<PolicyAction> PolicyActions { get; set; } = new List<PolicyAction>();
    }
}
