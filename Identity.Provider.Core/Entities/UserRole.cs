using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace Identity.Provider.Core.Entities
{
    [NotMapped] 
    public class UserRole : IdentityUserRole<string>
    {
       
    }
}
