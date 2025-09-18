using Identity.Provider.Core.Common;
using Identity.Provider.Core.Entities.Identity.Client;
using Microsoft.AspNetCore.Identity;
using static Identity.Provider.Core.Utility.Enums;

namespace Identity.Provider.Core.Entities
{
    public class User : IdentityUser, ISoftDelete<string?>, IAuditableEntity<string>
    {
        public User()
        {

        }
        public string? PasswordHash { get; set; }
        public Client? Client { get; set; }
        public int? ClientId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public Status Status { get; set; } = Status.Active;
        public UserType UserType { get; set; }
        public string? PinCode { get; set; }
        public byte PasswordLockedCount { get; set; }
        public byte PinLockedCount { get; set; } // Number of locked from pin
        public byte PinAccessFailedCount { get; set; }
        public DateTime? ExpireAt { get; set; }
        public string? BiometricKey { get; set; }
        public string? DeviceId { get; set; }
        public string? OperatingSystem { get; set; }
        public string? Location { get; set; }
        public DateTime? TwoFactorLoginExpireAt { get; set; }
        public DateTime? TwoFactorScopeExpireAt { get; set; }
        public DateTime? LastLoginDate { get; set; }
        public DateTime? DeletedAt { get; set; }
        public string? DeletedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsPhone { get; set; } // using to know if default credential sended by email or phone number for first time login
        public bool? IsTempCredential { get; set; } // is used to know the cuurent credential is Temp or user has changed 
    }
}
