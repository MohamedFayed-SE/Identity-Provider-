using Identity.Provider.Core.Common;

namespace Identity.Provider.Core.Entities.Identity.Client
{
    public class ClientClaim : IEntity<int>
    {
        public int Id { get; set; }
        public string Type { get; set; }
        public string Value { get; set; }
        public int ClientId { get; set; }
        public Client Client { get; set; }
    }
}
