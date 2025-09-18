using Identity.Provider.Core.Common;

namespace Identity.Provider.Core.Entities
{
    public class Action : BaseAuditableEntity<int, string>
    {
        public string Name { get; set; }
        public int DurationInMinutes { get; set; }
        public int NumberOfAttempedFailed { get; set; }
        public bool ChangeStatus { get; set; }
        public ICollection<PolicyAction> PolicyActions { get; set; }
    }
}
