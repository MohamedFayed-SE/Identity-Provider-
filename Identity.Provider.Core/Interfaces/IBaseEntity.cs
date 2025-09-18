using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;
using Identity.Provider.Core.Entities;
using Identity.Provider.Core.Entities.Identity.Client;

namespace Identity.Provider.Core.Interfaces
{
    public interface IBaseEntity
    {
        DateTime CreatedAt { get; set; }
        [ForeignKey("client")]
        public Client? Client { get; set; }
        
        public  int? ClientId { get; set; }

        // public bool IsDeleted { get; set; }
        // public DateTime DeetedDate { get; set; }
    }
}
