using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


//
using Identity.Provider.ApplicationServices.DTO.Identity;
using Identity.Provider.ApplicationServices.DTO.Responses;
using Identity.Provider.Core.Entities.Identity.Client;

namespace Identity.Provider.ApplicationServices.Interfaces.Identity
{
    public interface IClientService : IBaseServices<Client, ClientDto, int>
    {
        Task<ServiceResponse<ClientDto>> AddAPIScope(int clientId, string scopeName);
         Task<ClientConfigurationDto> GetClientConfigurationAsync(int clientId);
        Task<SuccessServiceResponse<List<Suffix>>> GetAllClientLookUpAsync();
         bool IsLockedEnabled(Client client);
         Task<Suffix> GetSuffixAsync(int clientId);
         Task<List<string>> GetAllowedOrigins(int clinetId);
        Task<ServiceResponse<string>> UpdateClientStatus(ClientStatusDto model);



    }
}
