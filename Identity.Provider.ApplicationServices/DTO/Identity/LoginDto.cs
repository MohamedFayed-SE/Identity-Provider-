using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Provider.ApplicationServices.ViewModels
{
    public class LoginDto
    {
        [Required, EmailAddress]
        public string Email { get; set; }
        [Required] //, RegularExpression("^(?=.*[0-9])(?=.*[a-z])(?=.*[A-Z])(?=.*[^a-zA-Z0-9]).{8,}$")]
        public string Password { get; set; }
        [Required]
        public int ClientId { get; set; }
    }
}
