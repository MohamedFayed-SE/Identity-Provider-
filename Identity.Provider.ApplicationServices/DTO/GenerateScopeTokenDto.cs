using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Provider.ApplicationServices.DTO
{
    public class GenerateScopeTokenDto
    {
        [Required]
        public string ScopeName { get; set; }
        [Required]
        public string TwoFactorValu {  get; set; }
    }
}
