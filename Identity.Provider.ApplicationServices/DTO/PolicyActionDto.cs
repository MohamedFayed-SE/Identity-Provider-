using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Identity.Provider.Core.Entities;

namespace Identity.Provider.ApplicationServices.DTO
{
    public class PolicyActionDto
    {
        public int Id { get; set; }
        public int PolicyId { get; set; }
        public string PolicyName { get; set; }
        public List<ActionPolicyDto> Actions { get; set; }
       
    }
    public class ActionPolicyDto
    {
        public int ActionId { get; set; }
        public string ActionName { get; set; }
        public int NumberOfAttempedFailed { get; set; }
        public int DurationInMinutes { get; set; }
        public int Order { get; set; }
        public bool ChangeStatus { get; set; }
    }




}
