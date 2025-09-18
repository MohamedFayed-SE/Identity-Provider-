using System.ComponentModel.DataAnnotations;
using Identity.Provider.ApplicationServices.ValidationAttributes;

namespace Identity.Provider.ApplicationServices.DTO
{
    public class ActionDto
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [RequiredIf("ChangeStatus", false)]
        public int DurationInMinutes {  get; set; }
        public int NumberOfAttempedFailed { get; set; }
        public bool ChangeStatus { get; set; } = false;
    }
}
