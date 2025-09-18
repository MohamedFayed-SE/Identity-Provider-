using Identity.Provider.Core.Common;

namespace Identity.Provider.Core.Entities
{
    public class PolicyAction : BaseAuditableEntity<int, string>
    {
        public int Id { get; set; }
        public int PolicyId { get; set; }
        public Policy Policy { get; set; }

        public int ActionId { get; set; }
        public Action Action { get; set; }
        public int ActionOrder { get; set; }

    }
}
