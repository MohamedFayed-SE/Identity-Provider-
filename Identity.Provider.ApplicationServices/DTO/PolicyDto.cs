using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Identity.Provider.Core.Entities;

namespace Identity.Provider.ApplicationServices.DTO
{
    public class PolicyDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        //public string? ClientName { get; set; }
        //public int ClientId { get; set; }
        public List<CreateActionPolicyDto> Actions { get; set; }
    }
    public class CreateActionPolicyDto
    {
        public int ActionId { get; set; }
        public int Order { get; set; }
    }
}
