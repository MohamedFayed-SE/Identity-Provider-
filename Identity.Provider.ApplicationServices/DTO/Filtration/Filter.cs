using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AspNetCoreRateLimit;

namespace Identity.Provider.ApplicationServices.DTO.Filteration
{
    public class Filter
    {
        public int Skip { get; set; }
        public int Take { get; set; }   
        public string? ClientName { get; set; }
    }
}
