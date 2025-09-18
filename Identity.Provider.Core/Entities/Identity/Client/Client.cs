using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Identity.Provider.Core.Common;
using Identity.Provider.Core.Entities.ValuObjects;
using Identity.Provider.Core.Utility;
using static Identity.Provider.Core.Utility.Enums;
//
//

namespace Identity.Provider.Core.Entities.Identity.Client
{
    public class Client : BaseAuditableEntity<int, string>
    {
        public int Id { get; set; }
        public string ClientId { get; set; } = null!;
        public string ClientName { get; set; } = null!;
        public string? Description { get; set; }
        public string? ClientUri { get; set; }
        public List<ClientGrantType> AllowedGrantTypes { get; set; }
        public bool AllowOfflineAccess { get; set; }
        public List<ClientScope> ClientScopes { get; set; }
        public int IdentityTokenLifetime { get; set; }
        public int AccessTokenLifetime { get; set; }
        public int RefreshTokenExpiration { get; set; }
       
        public List<ClientClaim>? Claims { get; set; }
        public List<ClientCorsOrigin>? AllowedCorsOrigins { get; set; }

        public int? PolicyId { get; set; }
        public Policy Policy { get; set; }

        public bool EnablePinCode { get; set; }
        public int? PinCodeComplexityId { get; set; }
        public CredentialComplexity? PinCodeComplexity { get; set; }

        public bool UsePinToLogin { get; set; }


        public bool EnablePassword { get; set; }
        public bool EnableDefaultCredential { get; set; }
        public int? PasswordComplexityId { get; set; }
        public CredentialComplexity? PasswordComplexity { get; set; }
        public int? CredenialExpiredEvery { get; set; } // Number In Monthes
        public int? NumberOfNonRepeatedCredential { get; set; } // number of records that will check on password does not repeated
        public bool AllowMultipleSessions { get; set; }

        public bool AllowSelfUserUnlock { get; set; }
        public bool EnableBiometric { get; set; }

        public bool EnableDeviceBinding { get; set; }
        public bool TwoFactorEnabled { get; set; }
        public bool AutoSignIn { get; set; }
        public ClientIdentifier Identifier { get; set; }
        public DateTime? ExpireAt { get; set; }
        public int? OTPExpirationInMin { get; set; }
        public bool VerifyIdentifers { get; set; }  
        public ClientStatus Status { get; set; }
        public ICollection<ClientNotification> ClientNotifications { get; set; } = new List<ClientNotification>();



    }
}
