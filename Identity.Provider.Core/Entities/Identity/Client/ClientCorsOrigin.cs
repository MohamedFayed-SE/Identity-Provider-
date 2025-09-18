using Identity.Provider.Core.Common;

namespace Identity.Provider.Core.Entities.Identity.Client
{
    public class ClientCorsOrigin : IEntity<int>
    {
        public int Id { get; set; }
        public string Origin { get; set; } = null!;
        public int ClientId { get; set; }
        public Client Client { get; set; }

    }
}
