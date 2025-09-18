using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Identity.Provider.ApplicationServices.DTO.Identity;
using Identity.Provider.ApplicationServices.DTO.Responses;
using Identity.Provider.Core.Entities;
using Identity.Provider.Core.Entities.Identity.Client;

namespace Identity.Provider.ApplicationServices.Interfaces.Lookups
{
    public interface IUserCredentialService : IBaseServices<UserCredential, UserCredential, int>
    {
        /// <summary>
        ///  should send the credential as a plan text
        /// </summary>
        /// <param name="model"></param>
        /// <param name="client"></param>
        /// <returns></returns>
        Task<UserCredential?> AddAsync(UserCredential model, int clientId);
        /// <summary>
        ///  should send the credential as a plan text
        /// </summary>
        /// <param name="model"></param>
        /// <param name="client"></param>
        /// <returns></returns>
        Task<UserCredential?> AddAsync(UserCredential model, Client client);
    }
}
