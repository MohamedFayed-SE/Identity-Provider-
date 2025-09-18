using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Identity.Provider.ApplicationServices.DTO;
using Identity.Provider.ApplicationServices.DTO.Identity;
using Identity.Provider.Core.Entities;

namespace Identity.Provider.ApplicationServices.Interfaces.Lookups
{
    public interface IActionService : IBaseServices<Core.Entities.Action, ActionDto, int>
    {

    }
}
