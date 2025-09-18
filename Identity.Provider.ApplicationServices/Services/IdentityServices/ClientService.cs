using AutoMapper;
using Identity.Provider.ApplicationServices.Customizations;
using Identity.Provider.ApplicationServices.DTO.Identity;
using Identity.Provider.ApplicationServices.DTO.Responses;
using Identity.Provider.ApplicationServices.Helper;
using Identity.Provider.ApplicationServices.Interfaces;
using Identity.Provider.ApplicationServices.Interfaces.Identity;
using Identity.Provider.Core.Entities.Identity.Client;
using Identity.Provider.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Identity.Provider.ApplicationServices.Services.IdentityServices
{
    public class ClientService : BaseService<Client, ClientDto, int>
        , IClientService
    {
        private readonly IGenericRepository<Client,int> _clientRepo;
        private readonly IGenericRepository<ClientCorsOrigin, int> _clientCorsRepo;
        private readonly UserManagerCustomization _userManager;
        // private readonly IGenericRepository<ClientProperty> _clientProPertiesRepo;
        private readonly IScopeServices _scopeService;
        private readonly IMapper _mapper;
        public ClientService(IGenericRepository<Client,int> clientRepo
            , IScopeServices scopeRepo
            , UserManagerCustomization userManager
            , IGenericRepository<ClientCorsOrigin, int> clientCorsRepo
            , IMapper mapper)
           : base(clientRepo, mapper)
        {
            _clientRepo = clientRepo;
            _clientCorsRepo = clientCorsRepo;
            _scopeService = scopeRepo;
            _mapper = mapper;
            _userManager = userManager;
        }


        public override async Task<ServiceResponse<IEnumerable<ClientDto>>> GetAllAsync()
        {
            var clients = await _clientRepo.GetAllAsync(new List<string>() {"AllowedGrantTypes", "ClientScopes", "Claims", "AllowedCorsOrigins" });
            return new ServiceResponse<IEnumerable<ClientDto>>(_mapper.Map<IEnumerable<ClientDto>>(clients));
        }
        public async Task<ServiceResponse<ClientDto>> AddAPIScope(int clientId, string scopeName)
        {
            var client = await _clientRepo.FindByAsync(s => s.Id == clientId, new List<string>() {"ClientScopes", "AllowedGrantTypes" });
      
            client.ClientScopes.Add(new ClientScope() { Scope = scopeName });

            await _clientRepo.UpdateAsync(client);
            await _clientRepo.SaveChangesAsync();

            return new ServiceResponse<ClientDto>(_mapper.Map<ClientDto>(client));

        }
        public override async Task<ServiceResponse<ClientDto>> AddAsync(ClientDto model)
        {
            var clientScopes = await _scopeService.GetScopesAsync(model.AllowedScopes);
            var scopeValidationResult = IsValidScopes(model, clientScopes);
            if (!scopeValidationResult.Succeeded)
                return new ValidationErrorServiceResponse<ClientDto>(scopeValidationResult.Errors);

            var result = await _clientRepo.AddAsync(model.ToEntity());
           // HandleClientSecrets(result);
            await _clientRepo.SaveChangesAsync();
            model.Id = result.Id;
            return new ServiceResponse<ClientDto>(model);
        }
        public override async Task<ServiceResponse<ClientDto>> UpdateAsync(ClientDto model)
        {
            try
            {
                var client = await _clientRepo.FindByAsync(s => s.Id == model.Id,
               new List<string>() { "ClientScopes", "AllowedGrantTypes", "Claims", "AllowedCorsOrigins" });
                if (client is null)
                    return new ValidationErrorServiceResponse<ClientDto>("Invalid Client");

                var clientScopes = await _scopeService.GetScopesAsync(model.AllowedScopes);
                var scopeValidationResult = IsValidScopes(model, clientScopes);
                if (!scopeValidationResult.Succeeded)
                    return new ValidationErrorServiceResponse<ClientDto>(scopeValidationResult.Errors);

                var UpdatedClient = model.ToEntity();

                ManualUpdateClient(client, UpdatedClient);
               
                
               
                
                await _clientRepo.UpdateAsync(client);
                await _clientRepo.SaveChangesAsync();

                return new ServiceResponse<ClientDto>(model);
            }
            catch (Exception ex)
            {
                throw ex;
            }


        }

        /// <summary>
        ///  get All Client Configuration Except Login Models Like  Enabled Password  ,Pin and  Biometrics to get it from grant Types
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        public async Task<ClientConfigurationDto> GetClientConfigurationAsync(int clientId)
        {
            var client = await _clientRepo.FindByAsync(s => s.Id == clientId);
            

            return client.GetClientConfigurations();
           
        }

        public bool IsLockedEnabled(Client client)
        {
           return client.IsLockedEnabled();
        }

        public async Task<ServiceResponse<string>> UpdateClientStatus(ClientStatusDto model)
        {
            var currentClientId=_userManager.GetCurrentUserClientId();
            var client=await _clientRepo.FindByAsync(s=>s.Id == currentClientId);

            if(model.ExpireAt.HasValue)
                client.ExpireAt = model.ExpireAt.Value;
            if(model.Status.HasValue)
                client.Status = model.Status.Value;
            await _clientRepo.UpdateAsync(client);

            return new SuccessServiceResponse<string>("Client Updated Successfully");

        }





        #region Private Methods
        private void ManualUpdateClient(Client client,Client UpdatedClient)
        {
           // client.Claims.Clear();
            client.ClientScopes = UpdatedClient.ClientScopes;
            client.AllowedGrantTypes = UpdatedClient.AllowedGrantTypes;
            client.AllowedCorsOrigins = UpdatedClient.AllowedCorsOrigins;
            client.EnableBiometric = UpdatedClient.EnableBiometric;
            client.ExpireAt = UpdatedClient.ExpireAt;
            client.EnableDefaultCredential = UpdatedClient.EnableDefaultCredential;
            client.EnablePassword = UpdatedClient.EnablePassword;
            client.PasswordComplexityId = UpdatedClient.PasswordComplexityId;
            client.EnablePinCode = UpdatedClient.EnablePinCode;
            client.PinCodeComplexityId = UpdatedClient.PinCodeComplexityId;
            client.UsePinToLogin = UpdatedClient.UsePinToLogin;
            client.TwoFactorEnabled = UpdatedClient.TwoFactorEnabled;
            client.Identifier = UpdatedClient.Identifier; 
            client.PolicyId = UpdatedClient.PolicyId;
            client.NumberOfNonRepeatedCredential = UpdatedClient.NumberOfNonRepeatedCredential;  
            client.CredenialExpiredEvery = UpdatedClient.CredenialExpiredEvery;
            client.AllowMultipleSessions = UpdatedClient.AllowMultipleSessions;
            client.AllowSelfUserUnlock = UpdatedClient.AllowSelfUserUnlock;
            client.ClientUri = UpdatedClient.ClientUri;
            client.Claims = UpdatedClient.Claims;
            client.AccessTokenLifetime = UpdatedClient.AccessTokenLifetime;
            client.ClientName = UpdatedClient.ClientName;
            client.ClientId = UpdatedClient.ClientId;
            client.ClientName = UpdatedClient.ClientName;
            client.AllowOfflineAccess = UpdatedClient.AllowOfflineAccess;
            client.AutoSignIn = UpdatedClient.AutoSignIn;
            client.ClientUri = UpdatedClient.ClientUri;
            client.OTPExpirationInMin = UpdatedClient.OTPExpirationInMin;
            client.VerifyIdentifers= UpdatedClient.VerifyIdentifers;
            client.Status = UpdatedClient.Status;
        }


        private ResultValidation IsValidScopes(ClientDto client, List<APiScopeDto> scopes)
        {
            var result = new ResultValidation();
            if (client.AllowedScopes.Count != scopes.Count)
            {
                result.Errors.Add("Invalid Scope Name");
                return result;
            }
            //foreach (var scope in scopes)
            //{
            //    if (scope.Coniguration.twoFactorAuthType.HasValue)
            //    {
            //        switch (scope.Coniguration.twoFactorAuthType)
            //        {
            //            case Enums.TwoFactorAuthType.Email:
            //                if (client.ClientConfiguration.Identifier != Enums.ClientIdentifier.Email &&
            //               client.ClientConfiguration.Identifier != Enums.ClientIdentifier.EmailAndPhoneNumber)
            //                    result.Errors.Add($"{scope.Name} should assign with Client Identifier Email");
            //                break;
            //            case Enums.TwoFactorAuthType.SMS:
            //                if (client.ClientConfiguration.Identifier != Enums.ClientIdentifier.PhoneNumber &&
            //               client.ClientConfiguration.Identifier != Enums.ClientIdentifier.EmailAndPhoneNumber)
            //                    result.Errors.Add($"{scope.Name} should assign with Client Identifier PhoneNumber");
            //                break;
            //            case Enums.TwoFactorAuthType.PinCode:
            //                if (!client.ClientConfiguration.EnablePinCode)
            //                    result.Errors.Add($"{scope.Name} should Enabled Pin Code");
            //                break;
            //            case Enums.TwoFactorAuthType.Biometric:
            //                if (client.ClientConfiguration.EnableBiometric)
            //                    result.Errors.Add($"{scope.Name} should Enabled EnableBiometric");
            //                break;

            //        }

            //    }

            //}
            result.Succeeded = result.Errors.Count == 0;
            return result;
        }
        public async Task<Suffix> GetSuffixAsync(int clientId)
        {
            return await _clientRepo.GetFirstOrDefaoultProjectedAsync(c => c.Id == clientId, selector: c => new Suffix()

            {
                ClientId = c.ClientId,
                Id = c.Id,

            });
        }
        public async Task<SuccessServiceResponse<List<Suffix>>> GetAllClientLookUpAsync()
        {
            var result = await _clientRepo.GetAllProjectedAsync(filter: null, selector: c => new Suffix()

            {
                ClientId = c.ClientId,
                Id = c.Id,

            }, includes: new List<string>());
            result.Add(new Suffix() { ClientId = "DashBoard Admin", Id = 0 });

            return new SuccessServiceResponse<List<Suffix>>(result);
        }

        public async Task<List<string>> GetAllowedOrigins(int clinetId)
        {
            return await _clientCorsRepo.FilterBy(s => s.ClientId == clinetId).Select(s=>s.Origin).ToListAsync();
        }

        #endregion
    }
}
