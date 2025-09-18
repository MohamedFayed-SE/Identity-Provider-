using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Identity.Provider.Core.Common;
using Identity.Provider.Core.Entities.Identity.Client;
using Identity.Provider.Core.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace Identity.Provider.Core.Entities
{
    public class Role : IdentityRole,ISoftDelete<string?>, IAuditableEntity<string?>

    {
        public Role()
        {
            
        }
        public Client? Client { get ; set ; }
        public int? ClientId { get ; set ; }
        public bool ManageClients { get ; set ; }
        public DateTime? CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? DeletedAt { get; set; }
        public string? DeletedBy { get ; set ; }
    }
}
