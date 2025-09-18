using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Provider.ApplicationServices.DTO.Identity
{
    public class ClientSecretDto
    {
         public int Id { get; set; }
       public string Value { get; set; }
        public string Description { get; set; }

        public DateTime? Expiration { get; set; }
    }
}
