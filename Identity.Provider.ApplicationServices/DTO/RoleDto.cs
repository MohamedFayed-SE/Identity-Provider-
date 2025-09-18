using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Identity.Provider.ApplicationServices.ValidationAttributes;

namespace Identity.Provider.ApplicationServices.DTO
{
    public class RoleDto
    {
        public string Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public List<string> Permissions { get; set; }
        [Required]
        public int ClientId {get;set;}
        public bool ManageClients { get; set; }
        [RequiredIf(nameof(ManageClients),true)]
        public List<int>? ManagedClientsIds { get; set; }
    }
}
