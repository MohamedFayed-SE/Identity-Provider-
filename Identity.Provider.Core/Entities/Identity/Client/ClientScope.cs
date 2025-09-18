using Identity.Provider.Core.Common;

namespace Identity.Provider.Core.Entities.Identity.Client
{
    public class ClientScope : IEntity<int>
    {
        public int Id { get; set; }
        public string Scope { get; set; }

        public int ClientId { get; set; }
        public Client Client { get; set; }
    }
}
