using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Provider.ApplicationServices.DTO.Identity
{
    public class RoleViewDto
    {
        public string Id { get; set; }
       public string Name { get; set; }
        public string ClientName { get; set; }
       public int ClientId { get; set; }
        public List<string> Permissions { get; set; }
        public bool ManageClients { get; set; }
        public List<string>? ManageClientsIds { get; set; }

    }
}
