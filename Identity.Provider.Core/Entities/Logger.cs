using Identity.Provider.Core.Entities.Identity.Client;
using Identity.Provider.Core.Entities.Identity.Scope;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Provider.Core.Entities
{
    public class Logger
    {
        public Guid Id { get; set; }
        public int ClientId { get; set; }
        public Client Client { get; set; }
        public int ScopeId { get; set; }
        public ApiScope Scope { get; set; }
        public string ScopeClaims { get; set; }
        public string Request { get; set; }
        public DateTime RequestDate { get; set; }
        public string Response { get; set; }
        public string Message { get; set; }
        public LogLevel LogLevel { get; set; }
    }

    public enum LogLevel
    {
        Erorr,
        Info,
        Warning,
    }
}
