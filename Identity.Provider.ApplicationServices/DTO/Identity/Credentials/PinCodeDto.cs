using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Provider.ApplicationServices.DTO.Identity.Credentials
{
    public class PinCodeDto
    {
        [Required]
        public string PinCode { get; set; }
        [Required]
        [Compare("PinCode")]
        public string ConfirmedPinCode { get; set; }
    }
}
