using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Identity.Provider.ApplicationServices.DTO.Responses
{
    public class CurrentUserInfo
    {
       
            public string? Name { get; set; }
            public int CredentialExpiryIn { get; set; }
            public Guid UserId { get; set; }
            public Guid SessionId { get; set; }
            public int? ClientIdentifier { get; set; }

            public string Role { get; set; }

            public string? ClientStatus { get; set; }
            public bool? AllowMultipleSessions { get; set; }
            public bool? TempCredential { get; set; }
            public List<string>  Permission { get; set; }
            public bool? EmailConfirmed { get; set; }
            public bool? PhoneNumberConfirmed { get; set; }
            public List<int> ManageClientsIds { get; set; }
            public bool ManageClients { get; set; }
           
        

    }
}
