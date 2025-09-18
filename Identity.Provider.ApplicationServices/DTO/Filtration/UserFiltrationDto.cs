using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Identity.Provider.ApplicationServices.DTO.Filteration;
using static Identity.Provider.Core.Utility.Enums;

namespace Identity.Provider.ApplicationServices.DTO.Filtration
{
    public class UserFiltrationDto:Filter
    {
      public string? UserName { get; set; }
      public string? Email { get; set; }
      public string? PhoneNumber { get; set; }
      public Status? Status  { get; set; }
      public bool? IsLocked { get; set; }
     
     
    }
}
