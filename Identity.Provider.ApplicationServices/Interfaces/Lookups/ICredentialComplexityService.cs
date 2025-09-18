using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Identity.Provider.ApplicationServices.DTO.Identity;
using Identity.Provider.ApplicationServices.DTO.Identity.Credentials;
using Identity.Provider.ApplicationServices.DTO.Responses;
using Identity.Provider.Core.Entities;
using Identity.Provider.Core.Entities.Identity.Client;

namespace Identity.Provider.ApplicationServices.Interfaces.Lookups
{
    public interface ICredentialComplexityService : IBaseServices<CredentialComplexity, CredentialComplexity, int>
    {
        bool IsValidComplixty(CredentialComplexity complexity, string credintial);
        ResultValidation IsValidCredintial(CredentialDto credintial, Client client);
       
    }
}
