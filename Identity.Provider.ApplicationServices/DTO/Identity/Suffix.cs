using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Provider.ApplicationServices.DTO.Identity
{
    public class Suffix
    {
        public int Id { get; set; }
        public string ClientId { get; set;} // channel Name or application Name

        public  string GetClientIdentifier(string identifierValue)
        {
            return ClientId + "_" + identifierValue;

        }
    }
}
