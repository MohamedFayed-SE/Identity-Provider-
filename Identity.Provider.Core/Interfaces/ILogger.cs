using Identity.Provider.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Provider.Core.Interfaces
{
    public interface ILoggerService
    {
        Task LogAsync(Logger logger);
    }

}
