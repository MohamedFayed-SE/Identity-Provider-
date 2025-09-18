using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Identity.Provider.Core.Common;

namespace Identity.Provider.Core.Entities.Identity.Client
{
    public class ClientGrantType: IEntity<int>
    {
        public int Id { get; set; }
        public string GrantType { get; set; }
        public int ClientId { get; set; }
        public Client Client { get; set; }
       
    }
}
