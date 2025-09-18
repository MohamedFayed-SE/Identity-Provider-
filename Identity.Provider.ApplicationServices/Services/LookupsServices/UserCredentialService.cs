using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using AutoMapper;

using Identity.Provider.ApplicationServices.DTO.Identity;
using Identity.Provider.ApplicationServices.DTO.Responses;
using Identity.Provider.ApplicationServices.Exceptions;
using Identity.Provider.ApplicationServices.Helper;
using Identity.Provider.ApplicationServices.Interfaces.Lookups;
using Identity.Provider.Core.Entities;
using Identity.Provider.Core.Entities.Identity.Client;
using Identity.Provider.Core.Interfaces;
using Identity.Provider.Core.Utility;
using Microsoft.EntityFrameworkCore;

namespace Identity.Provider.ApplicationServices.Services.LookupsServices
{
    public class UserCredentialService : BaseService<UserCredential, UserCredential, int>
        , IUserCredentialService
    {
        private readonly IGenericRepository<UserCredential, int> _userCredentialRepo;
        private readonly IGenericRepository<Client,int> _clientRepo;
        private readonly IMapper _mapper;
        public UserCredentialService(IGenericRepository<UserCredential, int> userCredentialRepo
            , IGenericRepository<Client, int> clientRepo
            , IMapper mapper)
           : base(userCredentialRepo, mapper)
        {
            _userCredentialRepo = userCredentialRepo;
            _clientRepo = clientRepo;
            _mapper = mapper;
        }
        /// <summary>
        ///  should send the credential as a plan text
        /// </summary>
        /// <param name="model"></param>
        /// <param name="client"></param>
        /// <returns></returns>
        public async Task<UserCredential?> AddAsync(UserCredential model, int clientId)
        {
            var client = await _clientRepo.FindByAsync(cp => cp.Id == clientId);
            
                return await AddUserCredintialAsync(model, client.NumberOfNonRepeatedCredential??0);
          
        }
        /// <summary>
        ///  should send the credential as a plan text
        /// </summary>
        /// <param name="model"></param>
        /// <param name="client"></param>
        /// <returns></returns>
        public async Task<UserCredential?> AddAsync(UserCredential model, Client client)
        {

            var numberOfNonRepeatedCredential = GetNumberOfSavedCredential(client); // client configuration number of saved Credentials
            if (numberOfNonRepeatedCredential > 0)
                return await AddUserCredintialAsync(model, numberOfNonRepeatedCredential);
            else
                return model;


        }



        #region Private Methods
        private async Task<UserCredential?> AddUserCredintialAsync(UserCredential credential, int numberOfNonRepeatedCredential)
        {
            var userCredintials = await _userCredentialRepo.FilterBy(s => s.UserId == credential.UserId).OrderBy(s => s.CreatedAt).ToListAsync();
            if (IsCredentialExists(userCredintials, credential))
                throw new ValidationErrorException("Credential is Alread Exist",Enums.ValidationResponseStatus.CredentialExist);

            HashCredentila(credential);

            if (numberOfNonRepeatedCredential == userCredintials.Count)
            {
                await _userCredentialRepo.DeleteAsync(userCredintials[0]);
                await base.AddAsync(credential);
            }
            else if (numberOfNonRepeatedCredential > userCredintials.Count)
                await base.AddAsync(credential);
            else
                throw new ValidationErrorException("Somthing Went Wrong Password Exceed The Configure Limit Of Historical Credintial", Enums.ValidationResponseStatus.InValidData);

            return credential;
        }

        private bool IsCredentialExists(List<UserCredential> userCredentials, UserCredential model)
        {
            return userCredentials.Any(s =>
            {
                return
                !string.IsNullOrWhiteSpace(s.Password) && Converter.Hasher.VerifyHashing(s.Password, model.Password)
                ||
                !string.IsNullOrWhiteSpace(s.PinCode) && Converter.Hasher.VerifyHashing(s.Password, model.PinCode);

            });

        }


        private void HashCredentila(UserCredential credential)
        {
            if (!string.IsNullOrWhiteSpace(credential.PinCode))
                credential.PinCode = Converter.Hasher.HashData(credential.PinCode);
            if (!string.IsNullOrWhiteSpace(credential.Password))
                credential.Password = Converter.Hasher.HashData(credential.Password);
        }

        private int GetNumberOfSavedCredential(Client client)
        {
            return client.NumberOfNonRepeatedCredential??0;

        }

        #endregion
    }
}
